using System.Globalization;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.Collections.BookOperationsDoorPickup;
using Vixly.Operations.Application.UseCases.Collections.CancelOperationsDoorPickup;
using Vixly.Operations.Application.UseCases.Collections.GetOperationsDoorPickupForm;
using Vixly.Operations.Application.UseCases.Collections.ListOperationsDoorPickups;
using Vixly.Operations.Application.UseCases.Collections.MoveOperationsDoorPickup;
using Vixly.Operations.Application.UseCases.Collections.ReceiveOperationsDoorPickup;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.DoorPickup;
using Vixly.Operations.Web.Security;
using Vixly.Operations.Web.Tenancy;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsDoorPickupDeskEndpoints.cs
//
// PURPOSE:
// The door pickup desk (door pickup design 2026-12-01, step 2): the pickups booked, and a pickup booked for a customer.
//
// RESPONSIBILITIES:
// - /staff/pickups: the pickups between two dates, by area; move one to another date or cancel it with a reason
// - /staff/pickups/new: find the customer (number or email) and the postal code, then book like the customer would
// - Step 3: ?show= waiting, on_route, missed, to_receive, received; /staff/pickups/{id}/receive when the goods are in
//
// IMPORTANT NOTES:
// - Static forms with antiforgery and the form guard (ADR-0019); the use cases check ops.door_pickups.manage and the plan
// - Not in the plan: 404, and the menu item is hidden
// =========================================================
public static class OperationsDoorPickupDeskEndpoints
{
    private const string Base = "/staff/pickups";

    public static IEndpointRouteBuilder MapOperationsDoorPickupDeskEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup(Base).RequireAuthorization().RequireFormToken();

        staff.MapGet("/", (HttpContext http, string? from, string? to, Guid? area, string? show, string? done, ListOperationsDoorPickupsUseCase list, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
            DeskAsync(http, Day(from), Day(to), area, null, done is "booked" or "moved" or "cancelled" or "received" ? texts["ui.door_pickups.done." + done].Value : null, list, brand, errors,
                show));

        staff.MapPost("/{requestId:guid}/receive", async (HttpContext http, Guid requestId, ReceiveOperationsDoorPickupUseCase receive, ListOperationsDoorPickupsUseCase list,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            ReceiveOperationsDoorPickupResponse response = await receive.ExecuteAsync(OperationsCurrentUser.Context(http),
                new ReceiveOperationsDoorPickupRequest { RequestId = requestId, PortalSlug = Slug(http) }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Base + "?show=received&done=received")
                : await DeskAsync(http, null, null, null, response.Error, null, list, brand, errors, ListOperationsDoorPickupsUseCase.ToReceive);
        });

        staff.MapGet("/new", (HttpContext http, string? customer, string? postal, GetOperationsDoorPickupFormUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
            FormAsync(http, customer, postal, null, null, get, brand, errors));

        staff.MapPost("/new", async (HttpContext http, BookOperationsDoorPickupUseCase book, GetOperationsDoorPickupFormUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            BookOperationsDoorPickupRequest request = new()
            {
                CustomerId = Guid.TryParse(form["customerId"].ToString(), out Guid customerId) ? customerId : Guid.Empty,
                ShipmentId = Guid.TryParse(form["shipment"].ToString(), out Guid shipment) ? shipment : Guid.Empty,
                Line1 = form["line1"].ToString(),
                Line2 = form["line2"].ToString(),
                City = form["city"].ToString(),
                Region = form["region"].ToString(),
                PostalCode = form["postalCode"].ToString(),
                Date = Day(form["date"].ToString()) ?? default,
                ReadyFrom = TimeOnly.TryParseExact(form["ready"].ToString(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly ready) ? ready : default,
                Phone = form["phone"].ToString(),
                Pieces = int.TryParse(form["pieces"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int pieces) ? pieces : 0,
                Weight = decimal.TryParse(form["weight"].ToString(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal weight) ? weight : null,
                Contents = form["contents"].ToString(),
                Note = form["note"].ToString(),
                RequestKey = Guid.TryParseExact(form["key"].ToString(), "N", out Guid key) ? key : null,
                PortalSlug = Slug(http),
                Kinds = form.Keys.Where(name => name.StartsWith("kind.", StringComparison.Ordinal)).Take(50)
                    .Select(name => new Vixly.Operations.Application.Collections.OperationsCollectionKindDraft(Guid.TryParse(name[5..], out Guid id) ? id : Guid.Empty,
                        int.TryParse(form[name].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) ? count : 0))
                    .Where(line => line.ItemTypeId != Guid.Empty && line.Count > 0).ToList()
            };
            BookOperationsDoorPickupResponse response = await book.ExecuteAsync(OperationsCurrentUser.Context(http), request, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Base + "?done=booked&from=" + request.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                : await FormAsync(http, form["customer"].ToString(), request.PostalCode, request, response.Error, get, brand, errors);
        });

        staff.MapPost("/{requestId:guid}/move", async (HttpContext http, Guid requestId, MoveOperationsDoorPickupUseCase move, ListOperationsDoorPickupsUseCase list,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);

            if (Day(form["date"].ToString()) is not { } date)
            {
                return await DeskAsync(http, Day(form["from"].ToString()), Day(form["to"].ToString()), null, OperationsCollectionErrors.DateInvalid, null, list, brand, errors);
            }

            MoveOperationsDoorPickupResponse response = await move.ExecuteAsync(OperationsCurrentUser.Context(http),
                new MoveOperationsDoorPickupRequest { RequestId = requestId, Date = date, PortalSlug = Slug(http) }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Base + "?done=moved&from=" + date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                : await DeskAsync(http, Day(form["from"].ToString()), Day(form["to"].ToString()), null, response.Error, null, list, brand, errors);
        });

        staff.MapPost("/{requestId:guid}/cancel", async (HttpContext http, Guid requestId, CancelOperationsDoorPickupUseCase cancel, ListOperationsDoorPickupsUseCase list,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            CancelOperationsDoorPickupResponse response = await cancel.ExecuteAsync(OperationsCurrentUser.Context(http),
                new CancelOperationsDoorPickupRequest { RequestId = requestId, Reason = form["reason"].ToString(), PortalSlug = Slug(http) }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Base + "?done=cancelled" + (Day(form["from"].ToString()) is { } from ? "&from=" + from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null))
                : await DeskAsync(http, Day(form["from"].ToString()), Day(form["to"].ToString()), null, response.Error, null, list, brand, errors);
        });

        return endpoints;
    }

    private static async Task<IResult> DeskAsync(HttpContext http, DateOnly? from, DateOnly? to, Guid? area, Error? error, string? info, ListOperationsDoorPickupsUseCase list,
        GetOperationsSignInBrandUseCase brand, OperationsErrorText errors, string? show = null)
    {
        ListOperationsDoorPickupsResponse response = await list.ExecuteAsync(OperationsCurrentUser.Context(http),
            new ListOperationsDoorPickupsRequest { From = from, To = to, AreaId = area, Show = show }, http.RequestAborted);

        if (!response.Succeeded && response.Error == OperationsCommonErrors.NotInPlan)
        {
            return Results.NotFound();
        }

        if (!response.Succeeded)
        {
            return OperationsStaffResults.Page<DoorPickupsPage>(http, new { Company = await OperationsStaffResults.CompanyAsync(http, brand), Refused = true, Error = errors.Describe(response.Error) });
        }

        return OperationsStaffResults.Page<DoorPickupsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Pickups,
            response.Areas,
            response.From,
            response.To,
            response.Show,
            Area = area,
            Error = errors.Describe(error),
            Info = info
        });
    }

    private static async Task<IResult> FormAsync(HttpContext http, string? customer, string? postal, BookOperationsDoorPickupRequest? entered, Error? error,
        GetOperationsDoorPickupFormUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        string? typed = string.IsNullOrWhiteSpace(customer) ? null : customer.Trim();
        GetOperationsDoorPickupFormResponse? response = typed is null && entered is null
            ? null
            : await get.ExecuteAsync(OperationsCurrentUser.Context(http),
                new GetOperationsDoorPickupFormRequest { Customer = typed ?? entered?.CustomerId.ToString(), PostalCode = string.IsNullOrWhiteSpace(postal) ? null : postal.Trim() },
                http.RequestAborted);

        if (response is { Succeeded: false } && response.Error == OperationsCommonErrors.NotInPlan)
        {
            return Results.NotFound();
        }

        return OperationsStaffResults.Page<DoorPickupFormPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            Customer = typed,
            Form = response is { Succeeded: true } ? response : null,
            Entered = entered,
            Key = Guid.NewGuid().ToString("N"),
            Error = errors.Describe(error ?? (response is { Succeeded: false } failed
                ? failed.Error == OperationsCommonErrors.NotFound ? OperationsCollectionErrors.CustomerNotFound : failed.Error
                : null))
        });
    }

    private static string Slug(HttpContext http) => OperationsTenantMiddleware.Host(http)?.CanonicalSlug ?? string.Empty;

    private static DateOnly? Day(string? text) =>
        DateOnly.TryParseExact(text?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? day : null;
}
