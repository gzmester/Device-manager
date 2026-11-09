using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for QR-koder — fuld CRUD + availability-flow.
/// Bruges af appens scanner: scan → check availability → checkout/checkin.
/// </summary>
public static class QrCodeEndpoints
{
    public static void MapQrCodeEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/qrcodes")
                       .WithTags("QrCodes")
                       .WithOpenApi();

        // GET /api/v1/qrcodes?isAvailable=true
        group.MapGet("/", async (
            IQrCodeService qrCodeService, bool? isAvailable) =>
        {
            var result = await qrCodeService.GetAllAsync(isAvailable);
            return Results.Ok(result);
        })
        .WithName("GetQrCodes")
        .WithSummary("Hent alle QR-koder (valgfrit filter: isAvailable)");

        // GET /api/v1/qrcodes/{id}
        group.MapGet("/{id:int}", async (
            int id, IQrCodeService qrCodeService) =>
        {
            var qr = await qrCodeService.GetByIdAsync(id);
            return qr is null ? Results.NotFound() : Results.Ok(qr);
        })
        .WithName("GetQrCodeById")
        .WithSummary("Hent QR-kode via ID");

        // GET /api/v1/qrcodes/code/{code} — hovedopslag efter scanning
        group.MapGet("/code/{code}", async (
            string code, IQrCodeService qrCodeService) =>
        {
            var qr = await qrCodeService.GetByCodeAsync(code);
            return qr is null ? Results.NotFound() : Results.Ok(qr);
        })
        .WithName("GetQrCodeByCode")
        .WithSummary("Hent QR-kode via selve koden (efter scanning)");

        // GET /api/v1/qrcodes/item/{itemName}
        group.MapGet("/item/{itemName}", async (
            string itemName, IQrCodeService qrCodeService) =>
        {
            var qr = await qrCodeService.GetByItemNameAsync(itemName);
            return qr is null ? Results.NotFound() : Results.Ok(qr);
        })
        .WithName("GetQrCodeByItemName")
        .WithSummary("Hent QR-kode via enhedsnavn");

        // GET /api/v1/qrcodes/code/{code}/available — check availability-flow
        group.MapGet("/code/{code}/available", async (
            string code, IQrCodeService qrCodeService) =>
        {
            var available = await qrCodeService.CheckAvailableAsync(code);
            return Results.Ok(new { code, isAvailable = available });
        })
        .WithName("CheckQrCodeAvailable")
        .WithSummary("Tjek om en QR-kode er tilgængelig (scanner-flow)");

        // POST /api/v1/qrcodes — opret
        group.MapPost("/", async (
            CreateQrCodeRequest request, IQrCodeService qrCodeService) =>
        {
            var created = await qrCodeService.CreateAsync(
                request.Code, request.ItemName, request.IsAvailable);
            return Results.Created($"/api/v1/qrcodes/{created.Id}", created);
        })
        .WithName("CreateQrCode")
        .WithSummary("Opret ny QR-kode");

        // PUT /api/v1/qrcodes/{id} — fuld opdatering
        group.MapPut("/{id:int}", async (
            int id, UpdateQrCodeRequest request, IQrCodeService qrCodeService) =>
        {
            var updated = await qrCodeService.UpdateAsync(
                id, request.Code, request.ItemName, request.IsAvailable);
            return Results.Ok(updated);
        })
        .WithName("UpdateQrCode")
        .WithSummary("Opdater QR-kode (kode, navn, availability)");

        // PATCH /api/v1/qrcodes/{id}/availability — checkout/checkin
        group.MapPatch("/{id:int}/availability", async (
            int id, SetAvailabilityRequest request, IQrCodeService qrCodeService) =>
        {
            var updated = await qrCodeService.SetAvailabilityAsync(id, request.IsAvailable);
            return Results.Ok(updated);
        })
        .WithName("SetQrCodeAvailability")
        .WithSummary("Sæt ledig/optaget (checkout = false, checkin = true)");

        // DELETE /api/v1/qrcodes/{id}
        group.MapDelete("/{id:int}", async (
            int id, IQrCodeService qrCodeService) =>
        {
            await qrCodeService.DeleteAsync(id);
            return Results.NoContent();
        })
        .WithName("DeleteQrCode")
        .WithSummary("Slet QR-kode");
    }
}

// ═══════════════════ REQUEST DTOs ═══════════════════
public record CreateQrCodeRequest(string Code, string ItemName, bool IsAvailable = true);
public record UpdateQrCodeRequest(string Code, string ItemName, bool IsAvailable);
public record SetAvailabilityRequest(bool IsAvailable);