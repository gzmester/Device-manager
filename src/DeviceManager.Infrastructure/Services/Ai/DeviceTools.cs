using System.ComponentModel;
using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Infrastructure.Services.Ai;

/// <summary>
/// Værktøjer AI-søgningen kan vælge imellem. Almindelige C#-metoder der kun læser
/// fra en færdig liste af enheder — AI'en skriver aldrig selv forespørgsler.
/// [Description] er det AI'en ser og bruger til at vælge værktøj og parametre.
/// </summary>
public class DeviceTools
{
    // Databasen har pladsholdere som 1970-01-01 — samme regel som frontenden (utils/devices.js)
    private const int MinValidYear = 2000;
    private const int MaxRows = 10;

    private readonly IReadOnlyList<DeviceFact> _devices;
    private readonly DateTime _today;

    public DeviceTools(IReadOnlyList<DeviceFact> devices, DateTime? today = null)
    {
        _devices = devices;
        _today = (today ?? DateTime.UtcNow).Date;
    }

    // ═══════════════════ VÆRKTØJER ═══════════════════

    [Description("Tæller enheder, eventuelt filtreret. Brug til spørgsmål som 'hvor mange enheder ...'.")]
    public ToolResult CountDevices(
        [Description("Status, fx Aktiv, Til_Refurb, Afhentet_af_Refurb, Userinaktiv, Brugt_lager, Reservedele, Tyveri")] string? status = null,
        [Description("Kategori, fx Laptop, Desktop, Mac, iPhone")] string? category = null,
        [Description("Afdeling for enhedens nuværende ejer")] string? department = null,
        [Description("IT-afdeling der har ansvaret for enheden")] string? itDepartment = null,
        [Description("Styresystem, fx Windows, macOS")] string? os = null,
        [Description("true = garantien er udløbet, false = garantien gælder stadig")] bool? warrantyExpired = null,
        [Description("Kun enheder ældre end dette antal år (regnet fra modtaget dato)")] int? olderThanYears = null,
        [Description("Kun enheder der ikke har været logget på i mindst dette antal dage")] int? notLoggedOnDays = null)
    {
        var filter = Filter(status, category, department, itDepartment, os, warrantyExpired, olderThanYears, notLoggedOnDays);
        if (filter.Error is not null) return filter.Error;

        return new ToolResult
        {
            Count = filter.Devices.Count,
            Total = _devices.Count,
            Filters = filter.Applied,
            Notes = filter.Notes
        };
    }

    [Description("Fordeler enheder i grupper og tæller hver gruppe, størst først. Brug til 'hvilken afdeling har flest', 'fordeling på status' osv.")]
    public ToolResult GroupDevices(
        [Description("Hvad der grupperes efter: status, category, department, itDepartment, os eller model")] string groupBy,
        [Description("Status-filter")] string? status = null,
        [Description("Kategori-filter")] string? category = null,
        [Description("Afdelings-filter")] string? department = null,
        [Description("IT-afdelings-filter")] string? itDepartment = null,
        [Description("Styresystem-filter")] string? os = null,
        [Description("true = kun udløbet garanti")] bool? warrantyExpired = null,
        [Description("Kun enheder ældre end dette antal år")] int? olderThanYears = null,
        [Description("Kun enheder ikke logget på i mindst dette antal dage")] int? notLoggedOnDays = null)
    {
        var selector = GroupSelector(groupBy);
        if (selector is null)
            return ToolResult.Fail($"Kan ikke gruppere efter '{groupBy}'.",
                ["status", "category", "department", "itDepartment", "os", "model"]);

        var filter = Filter(status, category, department, itDepartment, os, warrantyExpired, olderThanYears, notLoggedOnDays);
        if (filter.Error is not null) return filter.Error;

        var groups = filter.Devices
            .GroupBy(d => Clean(selector(d)) ?? "Ukendt")
            .Select(g => new GroupCount { Value = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count).ThenBy(g => g.Value)
            .ToList();

        return new ToolResult
        {
            Count = filter.Devices.Count,
            Total = _devices.Count,
            Filters = filter.Applied,
            Groups = groups.Take(MaxRows).ToList(),
            Notes = groups.Count > MaxRows
                ? [.. filter.Notes, $"Viser de {MaxRows} største af {groups.Count} grupper."]
                : filter.Notes
        };
    }

    [Description("Finder konkrete enheder og viser op til 10 af dem. Brug når der spørges efter bestemte enheder, hostnames eller modeller.")]
    public ToolResult FindDevices(
        [Description("Tekst der skal findes i hostname eller modelnavn")] string? search = null,
        [Description("Status-filter")] string? status = null,
        [Description("Kategori-filter")] string? category = null,
        [Description("Afdelings-filter")] string? department = null,
        [Description("Styresystem-filter")] string? os = null,
        [Description("true = kun udløbet garanti")] bool? warrantyExpired = null,
        [Description("Kun enheder ikke logget på i mindst dette antal dage")] int? notLoggedOnDays = null)
    {
        var filter = Filter(status, category, department, null, os, warrantyExpired, null, notLoggedOnDays);
        if (filter.Error is not null) return filter.Error;

        var matches = filter.Devices.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            matches = matches.Where(d =>
                d.Hostname.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (d.ModelName?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
            filter.Applied["search"] = term;
        }

        var list = matches.OrderBy(d => d.Hostname).ToList();
        return new ToolResult
        {
            Count = list.Count,
            Total = _devices.Count,
            Filters = filter.Applied,
            Devices = list.Take(MaxRows).Select(d => new DeviceRow
            {
                Hostname = d.Hostname,
                Model = Clean(d.ModelName),
                Category = Clean(d.Category),
                Status = Clean(d.Status),
                Department = Clean(d.Department)
            }).ToList(),
            Notes = list.Count > MaxRows ? [.. filter.Notes, $"Viser {MaxRows} af {list.Count} enheder."] : filter.Notes
        };
    }

    [Description("Viser hvilke værdier der findes for et felt, med antal. Brug til 'hvilke kategorier/afdelinger/statusser findes der'.")]
    public ToolResult ListValues(
        [Description("Feltet: status, category, department, itDepartment eller os")] string field)
    {
        // Uden samlet antal — så det ikke forveksles med svaret på et "hvor mange"-spørgsmål
        var result = GroupDevices(field);
        result.Count = null;
        result.Total = null;
        return result;
    }

    // ═══════════════════ FILTRERING ═══════════════════

    private FilterResult Filter(string? status, string? category, string? department, string? itDepartment,
        string? os, bool? warrantyExpired, int? olderThanYears, int? notLoggedOnDays)
    {
        var result = new FilterResult { Devices = _devices.ToList() };

        // Tekstfiltre — værdien slås op blandt de værdier der faktisk findes
        foreach (var (name, value, selector) in new (string, string?, Func<DeviceFact, string?>)[]
        {
            ("status", status, d => d.Status),
            ("category", category, d => d.Category),
            ("department", department, d => d.Department),
            ("itDepartment", itDepartment, d => d.ItDepartment),
            ("os", os, d => d.Os)
        })
        {
            if (string.IsNullOrWhiteSpace(value)) continue;

            var known = _devices.Select(d => Clean(selector(d))).OfType<string>().Distinct().ToList();
            var match = Resolve(value, known);
            if (match is null)
            {
                result.Error = ToolResult.Fail($"Ukendt {name}: '{value}'.", known.OrderBy(v => v).Take(30).ToList());
                return result;
            }

            result.Devices = result.Devices.Where(d => Clean(selector(d)) == match).ToList();
            result.Applied[name] = match;
        }

        if (warrantyExpired is not null)
        {
            var unknown = result.Devices.Count(d => ValidDate(d.Warranty) is null);
            result.Devices = result.Devices
                .Where(d => ValidDate(d.Warranty) is { } w && (w < _today) == warrantyExpired)
                .ToList();
            result.Applied["warrantyExpired"] = warrantyExpired;
            if (unknown > 0) result.Notes.Add($"{unknown} enheder har ingen gyldig garantidato og er ikke talt med.");
        }

        if (olderThanYears is > 0)
        {
            var cutoff = _today.AddYears(-olderThanYears.Value);
            var unknown = result.Devices.Count(d => Received(d) is null);
            result.Devices = result.Devices.Where(d => Received(d) is { } r && r < cutoff).ToList();
            result.Applied["olderThanYears"] = olderThanYears;
            if (unknown > 0) result.Notes.Add($"{unknown} enheder har ingen gyldig modtaget dato og er ikke talt med.");
        }

        if (notLoggedOnDays is > 0)
        {
            var cutoff = _today.AddDays(-notLoggedOnDays.Value);
            var unknown = result.Devices.Count(d => PastDate(d.DeviceLogon) is null);
            result.Devices = result.Devices.Where(d => PastDate(d.DeviceLogon) is { } l && l < cutoff).ToList();
            result.Applied["notLoggedOnDays"] = notLoggedOnDays;
            if (unknown > 0) result.Notes.Add($"{unknown} enheder har ingen gyldig logon-dato og er ikke talt med.");
            if (result.Devices.Count > 0)
                result.Notes.Add("Logon-data er ikke opdateret løbende, så tallet kan være højere end i virkeligheden.");
        }

        return result;
    }

    private static Func<DeviceFact, string?>? GroupSelector(string groupBy) => Normalize(groupBy) switch
    {
        "status" => d => d.Status,
        "category" or "kategori" => d => d.Category,
        "department" or "afdeling" => d => d.Department,
        "itdepartment" or "itafdeling" => d => d.ItDepartment,
        "os" or "styresystem" => d => d.Os,
        "model" or "modelname" => d => d.ModelName,
        _ => null
    };

    /// <summary>
    /// Finder den værdi brugeren mener: præcis match (uden store/små bogstaver,
    /// mellemrum og _), ellers den ene værdi der indeholder teksten. Flere mulige = null.
    /// </summary>
    private static string? Resolve(string input, IReadOnlyList<string> known)
    {
        var wanted = Normalize(input);
        var exact = known.FirstOrDefault(k => Normalize(k) == wanted);
        if (exact is not null) return exact;

        var partial = known.Where(k => Normalize(k).Contains(wanted)).ToList();
        return partial.Count == 1 ? partial[0] : null;
    }

    private static string Normalize(string value)
        => new(value.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static DateTime? ValidDate(DateTime? date) => date is { } d && d.Year >= MinValidYear ? d.Date : null;

    private DateTime? PastDate(DateTime? date) => ValidDate(date) is { } d && d <= _today ? d : null;

    // Alder regnes fra modtaget dato, ellers registreringsdato (som DeviceKpis.vue)
    private DateTime? Received(DeviceFact d) => PastDate(d.BssDate) ?? PastDate(d.Registration);

    private class FilterResult
    {
        public List<DeviceFact> Devices { get; set; } = [];
        public Dictionary<string, object?> Applied { get; } = [];
        public List<string> Notes { get; } = [];
        public ToolResult? Error { get; set; }
    }
}

/// <summary>Resultatet AI'en får tilbage fra et værktøj (sendes som JSON).</summary>
public class ToolResult
{
    public int? Count { get; set; }
    public int? Total { get; set; }
    public Dictionary<string, object?>? Filters { get; set; }
    public List<GroupCount>? Groups { get; set; }
    public List<DeviceRow>? Devices { get; set; }
    public List<string>? Notes { get; set; }
    public string? Error { get; set; }
    public List<string>? ValidValues { get; set; }

    public static ToolResult Fail(string error, List<string> validValues)
        => new() { Error = error, ValidValues = validValues };
}

public class GroupCount
{
    public string Value { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DeviceRow
{
    public string Hostname { get; set; } = string.Empty;
    public string? Model { get; set; }
    public string? Category { get; set; }
    public string? Status { get; set; }
    public string? Department { get; set; }
}
