using Vixly.Contracts.Operations.Internal;
using Vixly.Contracts.Operations.Pickups;
using Vixly.Operations.Api.Internal;
using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.UseCases.Collections.BookMyOperationsPickup;
using Vixly.Operations.Application.UseCases.Collections.CancelMyOperationsPickup;
using Vixly.Operations.Application.UseCases.Collections.GetMyOperationsPickupOptions;
using Vixly.Operations.Application.UseCases.Collections.ListMyOperationsPickups;

namespace Vixly.Operations.Api.Endpoints;

// =========================================================
// FILE: OperationsInternalPickupEndpoints.cs
//
// PURPOSE:
// The customer portal’s door pickups (door pickup design 2026-12-01, step 2).
//
// RESPONSIBILITIES:
// - /internal/v1/customers/me/pickups: list, options for an address, book, cancel
//
// IMPORTANT NOTES:
// - Customer scope only; the session header names the customer and every read checks ownership (S-3)
// - Door pickup must be in the plan and offered by the company
// =========================================================
public static class OperationsInternalPickupEndpoints
{
    public static IEndpointRouteBuilder MapOperationsInternalPickupEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder pickups = endpoints.MapGroup("/internal/v1/customers/me/pickups")
            .WithMetadata(new OperationsInternalEndpointMetadata(OperationsCallerClaims.CustomerScope, true));

        pickups.MapGet("/", async (HttpContext http, ListMyOperationsPickupsUseCase useCase, CancellationToken cancellationToken) =>
        {
            ListMyOperationsPickupsResponse response = await useCase.ExecuteAsync(Context(http), new ListMyOperationsPickupsRequest { SessionToken = Session(http) }, cancellationToken);
            return response.Succeeded ? Results.Ok(new CustomerPickupsDto(response.Pickups.Select(Row).ToList(), response.Offered)) : OperationsApiErrors.Problem(http, response.Error!);
        });

        pickups.MapGet("/options", async (HttpContext http, string? postal, string? city, GetMyOperationsPickupOptionsUseCase useCase, CancellationToken cancellationToken) =>
        {
            GetMyOperationsPickupOptionsResponse response = await useCase.ExecuteAsync(Context(http),
                new GetMyOperationsPickupOptionsRequest { SessionToken = Session(http), PostalCode = Blank(postal), City = Blank(city) }, cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            OperationsCollectionOptions options = response.Options;
            return Results.Ok(new CustomerPickupOptionsDto(
                options.Area is { } area
                    ? new CustomerPickupAreaDto(area.Name, area.WindowFrom, area.WindowTo, area.CutoffDays, area.CutoffTime, area.Fee.ToString(), area.FeeAmount, area.FreeFromPieces, area.MissedFee,
                        options.CurrencyCode)
                    : null,
                options.Dates.Select(date => new CustomerPickupDateDto(date.Date, date.Full)).ToList(),
                options.Shipments.Select(shipment => new CustomerPickupShipmentDto(shipment.Id, shipment.Label)).ToList(),
                options.NotCovered,
                response.Line1, response.Line2, response.City, response.Region, response.PostalCode, response.CountryCode, response.Phone,
                options.Kinds.Select(kind => new CustomerPickupKindDto(kind.Id, kind.Name)).ToList()));
        });

        pickups.MapPost("/", async (HttpContext http, CustomerPickupBody body, BookMyOperationsPickupUseCase useCase, CancellationToken cancellationToken) =>
        {
            BookMyOperationsPickupResponse response = await useCase.ExecuteAsync(Context(http), new BookMyOperationsPickupRequest
            {
                SessionToken = Session(http),
                ShipmentId = body.ShipmentId,
                Line1 = body.Line1,
                Line2 = body.Line2,
                City = body.City,
                Region = body.Region,
                PostalCode = body.PostalCode,
                CountryCode = body.CountryCode,
                Date = body.Date,
                ReadyFrom = body.ReadyFrom,
                Phone = body.Phone,
                Pieces = body.Pieces,
                Weight = body.Weight,
                Contents = body.Contents,
                Note = body.Note,
                RequestKey = body.RequestKey,
                PortalSlug = body.PortalSlug,
                Kinds = (body.Kinds ?? Array.Empty<CustomerPickupKindLineDto>()).Take(50).Select(line => new OperationsCollectionKindDraft(line.ItemTypeId, line.Count)).ToList()
            }, cancellationToken);
            return response.Succeeded ? Results.Ok(new CustomerPickupBookedDto(response.RequestId, response.Number)) : OperationsApiErrors.Problem(http, response.Error!);
        });

        pickups.MapPost("/{requestId:guid}/cancel", async (HttpContext http, Guid requestId, CustomerPickupCancelBody body, CancelMyOperationsPickupUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            CancelMyOperationsPickupResponse response = await useCase.ExecuteAsync(Context(http),
                new CancelMyOperationsPickupRequest { SessionToken = Session(http), RequestId = requestId, PortalSlug = body.PortalSlug }, cancellationToken);
            return response.Succeeded ? Results.NoContent() : OperationsApiErrors.Problem(http, response.Error!);
        });

        return endpoints;
    }

    private static CustomerPickupDto Row(OperationsCollectionRow row) => new(row.Id, row.Number, row.PickupDate, row.ReadyFrom, row.WindowTo, row.AreaName, row.Address, row.Pieces,
        row.Contents, row.Status.ToString(), row.CancelReason, row.Fee, row.CurrencyCode, row.ShipmentNumber, row.Changeable, row.MissReason, row.PiecesTaken, row.Withdrawn, row.Kinds,
        row.PaidAtDoor);

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static OperationsAuthorizationContext Context(HttpContext http) => OperationsInternalPackageEndpoints.Context(http);

    private static string Session(HttpContext http) => OperationsInternalPackageEndpoints.Session(http);
}
