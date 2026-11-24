using System.Diagnostics;
using System.Text.Json;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using DeviceManager.Core.ValueObjects;
using Microsoft.Extensions.AI;

namespace DeviceManager.Infrastructure.Services.Ai;

/// <summary>
/// AI-søgning som et fast workflow (ikke en agent) — altid præcis to AI-kald:
///   1. AI'en vælger værktøj(er) og parametre ud fra spørgsmålet
///   2. C# kører værktøjerne mod databasen (tallene kommer herfra, ikke fra AI'en)
///   3. AI'en formulerer et kort svar ud fra værktøjernes resultat
/// Kun læsning — ingen værktøjer kan ændre data.
/// </summary>
public class AiSearchService : IAiSearchService
{
    // Højst så mange værktøjskald pr. spørgsmål — beskytter mod løbske svar
    private const int MaxToolCalls = 3;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver(),
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly IChatClient _chatClient;
    private readonly IDeviceFactRepository _deviceFacts;
    private readonly AiSearchOptions _options;

    public AiSearchService(IChatClient chatClient, IDeviceFactRepository deviceFacts, AiSearchOptions options)
    {
        _chatClient = chatClient;
        _deviceFacts = deviceFacts;
        _options = options;
    }

    public bool IsEnabled => _options.Enabled;
    public string Model => _options.Model;

    public async Task<AiAnswer> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        var devices = await _deviceFacts.GetAllAsync(cancellationToken);
        var tools = new DeviceTools(devices);
        var functions = CreateFunctions(tools);

        // ── Trin 1: AI'en vælger værktøj ──
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, ToolPrompt(devices)),
            new(ChatRole.User, question)
        };

        var choice = await _chatClient.GetResponseAsync(messages, new ChatOptions
        {
            Tools = [.. functions.Values],
            ToolMode = ChatToolMode.Auto,
            Temperature = 0
        }, cancellationToken);

        var calls = choice.Messages
            .SelectMany(m => m.Contents.OfType<FunctionCallContent>())
            .Take(MaxToolCalls)
            .ToList();

        // Intet værktøj valgt → vi svarer ikke ud fra AI'ens egen "viden"
        if (calls.Count == 0)
            return Answer("Det kan jeg ikke svare på ud fra enhedsdataene. Prøv at spørge om antal, fordeling " +
                          "eller bestemte enheder — fx status, kategori, afdeling, garanti eller alder.", [], stopwatch);

        // ── Trin 2: C# kører værktøjerne ──
        var results = new List<AIContent>();
        var used = new List<AiToolCall>();
        var notes = new List<string>();
        var toolResults = new List<ToolResult>();
        foreach (var call in calls)
        {
            ToolResult result;
            if (functions.TryGetValue(call.Name, out var function))
            {
                try
                {
                    // AIFunction returnerer resultatet som JSON — læses tilbage til ToolResult
                    var raw = await function.InvokeAsync(new AIFunctionArguments(call.Arguments ?? new Dictionary<string, object?>()), cancellationToken);
                    result = JsonSerializer.Deserialize<ToolResult>(JsonSerializer.Serialize(raw, JsonOptions), JsonOptions)
                             ?? ToolResult.Fail("Værktøjet gav intet resultat.", []);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    result = ToolResult.Fail("Værktøjet kunne ikke køres med de parametre.", []);
                }
            }
            else
            {
                result = ToolResult.Fail($"Ukendt værktøj '{call.Name}'.", [.. functions.Keys]);
            }

            // Forbehold vises ordret i svaret i stedet for at AI'en omformulerer dem —
            // en lille model blander dem ellers sammen med selve tallet
            notes.AddRange(result.Notes ?? []);
            result.Notes = null;
            toolResults.Add(result);

            results.Add(new FunctionResultContent(call.CallId, JsonSerializer.Serialize(result, JsonOptions)));
            used.Add(new AiToolCall
            {
                Name = call.Name,
                Args = (call.Arguments ?? new Dictionary<string, object?>())
                    .Where(a => a.Value is not null && a.Value.ToString() != "")
                    .ToDictionary(a => a.Key, a => (object?)a.Value!.ToString())
            });
        }

        // Bedt om at ændre data? Svar fast fra kode og spring AI'ens formulering over —
        // en lille model kan finde på at skrive "Slettede 2 enheder", selvom intet værktøj kan ændre noget
        if (WriteIntent.IsMatch(question))
            return Answer(ReadOnlyAnswer(toolResults), used, stopwatch, notes.Distinct());

        // ── Trin 3: AI'en formulerer svaret ──
        var answerMessages = new List<ChatMessage>
        {
            new(ChatRole.System, AnswerPrompt),
            new(ChatRole.User, question),
            new(ChatRole.Assistant, [.. calls]),
            new(ChatRole.Tool, results)
        };

        var answer = await _chatClient.GetResponseAsync(answerMessages, new ChatOptions { Temperature = 0 }, cancellationToken);

        // Ét enkelt svar skal ikke stå som punkt ("- 1932 enheder ...")
        var text = answer.Text.Trim();
        if (!text.Contains('\n') && text.StartsWith("- ")) text = text[2..];

        return Answer(text, used, stopwatch, notes.Distinct());
    }

    private static string ReadOnlyAnswer(List<ToolResult> results)
    {
        const string prefix = "Jeg kan kun læse data og har ikke ændret noget.";
        var first = results.FirstOrDefault(r => r.Count is not null);
        if (first is null) return prefix;

        var filters = first.Filters is { Count: > 0 }
            ? " med " + string.Join(", ", first.Filters.Select(f => $"{f.Key} {f.Value}"))
            : "";
        return $"{prefix} Der er {first.Count} enheder{filters}.";
    }

    // Ord der tyder på, at brugeren vil ændre data
    private static readonly System.Text.RegularExpressions.Regex WriteIntent = new(
        @"\b(slet|fjern|ændr|opdat|opret|tilføj|flyt|skift|sæt|delete|remove|update|create|insert|drop)\w*",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    private AiAnswer Answer(string text, List<AiToolCall> used, Stopwatch stopwatch, IEnumerable<string>? notes = null) => new()
    {
        Answer = text,
        ToolsUsed = used,
        Notes = notes?.ToList() ?? [],
        Model = _options.Model,
        DurationMs = stopwatch.ElapsedMilliseconds
    };

    private static Dictionary<string, AIFunction> CreateFunctions(DeviceTools tools)
    {
        var definitions = new (string Name, string Method)[]
        {
            ("count_devices", nameof(DeviceTools.CountDevices)),
            ("group_devices", nameof(DeviceTools.GroupDevices)),
            ("find_devices", nameof(DeviceTools.FindDevices)),
            ("list_values", nameof(DeviceTools.ListValues))
        };

        return definitions.ToDictionary(
            d => d.Name,
            d => AIFunctionFactory.Create(
                typeof(DeviceTools).GetMethod(d.Method)!,
                tools,
                new AIFunctionFactoryOptions { Name = d.Name, SerializerOptions = JsonOptions }));
    }

    // Kendte værdier gives med, så AI'en rammer de rigtige navne (fx Til_Refurb)
    private static string ToolPrompt(IReadOnlyList<DeviceFact> devices)
    {
        static string Values(IEnumerable<string?> values) => string.Join(", ",
            values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v!.Trim()).Distinct().OrderBy(v => v));

        return $"""
            Du hjælper IT-medarbejdere med spørgsmål om enhederne i Device Manager.
            Du skal ALTID bruge et af værktøjerne for at finde svaret — gæt aldrig et tal.
            Hvis spørgsmålet ikke handler om enhederne, eller ingen værktøjer passer, så brug ingen værktøjer.

            Vælg værktøj sådan:
            - "Hvor mange ..." → count_devices med ALLE de filtre spørgsmålet nævner
              (fx "Mac-enheder ældre end 5 år" → category=Mac, olderThanYears=5)
            - "Hvilken ... har flest", "fordeling", "fordelt på" → group_devices
            - "Vis", "find", "hvilke enheder", et bestemt hostname eller model → find_devices
            - "Hvilke kategorier/afdelinger/statusser findes der" → list_values
            Du kan kun læse data. Ønsker om at slette, ændre eller oprette noget kan ikke udføres.

            Kendte værdier:
            - status: {Values(devices.Select(d => d.Status))}
            - category: {Values(devices.Select(d => d.Category))}
            - os: {Values(devices.Select(d => d.Os))}
            - itDepartment: {Values(devices.Select(d => d.ItDepartment))}
            Afdelinger (department) er mange — brug list_values med field=department, hvis du er i tvivl.
            Dags dato: {DateTime.UtcNow:yyyy-MM-dd}.
            """;
    }

    private const string AnswerPrompt = """
        Du svarer IT-medarbejdere på dansk, kort og præcist (1-3 sætninger, eller en kort punktliste).
        Brug KUN tallene i værktøjernes resultater — find aldrig selv på tal eller navne.
        Start svaret med tallet "count" — det er antallet der matcher filtrene. "total" er alle enheder i systemet;
        nævn det kun, hvis der spørges om en andel eller procent.
        Hvis resultatet har "error", så forklar kort hvad der gik galt og nævn nogle af de gyldige værdier.
        Hvis resultatet har "devices", så skriv én kort sætning og list enhederne som punkter:
        "- hostname: model, kategori, status, afdeling" (udelad felter der mangler).
        Hvis resultatet har "groups", så list grupperne som punkter: "- navn: antal".
        Du har IKKE ændret, slettet eller oprettet noget — skriv aldrig at du har.
        """;
}
