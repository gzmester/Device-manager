using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for rapporter (afvigelser i enhedsbestanden).
/// Kun læsning — rapporterne beregnes ud fra itreg ved hvert kald.
/// </summary>
public static class ReportEndpoints
{
    public static void MapReportEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/reports")
                       .WithTags("Reports")
                       .WithOpenApi();

        // GET /api/v1/reports
        group.MapGet("/", async (IReportService reportService) =>
        {
            var reports = await reportService.GetReportsAsync();
            return Results.Ok(reports);
        })
        .WithName("GetReports")
        .WithSummary("Hent afvigelser i enhedsbestanden");
    }
}
