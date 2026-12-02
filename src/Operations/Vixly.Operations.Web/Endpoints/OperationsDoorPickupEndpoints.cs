using System.Globalization;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.Collections.ChangeOperationsCollectionAreaDate;
using Vixly.Operations.Application.UseCases.Collections.GetOperationsCollectionArea;
using Vixly.Operations.Application.UseCases.Collections.GetOperationsDoorPickupSettings;
using Vixly.Operations.Application.UseCases.Collections.SaveOperationsCollectionArea;
using Vixly.Operations.Application.UseCases.Collections.SaveOperationsDoorPickupSettings;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.DoorPickup;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsDoorPickupEndpoints.cs
//
// PURPOSE:
// Settings → Door pickup and its pickup areas (door pickup design 2026-12-01, section 4.1).
//
// RESPONSIBILITIES:
// - /staff/settings/door-pickup (offered), /staff/settings/door-pickup/areas/new and /{id} (an area), /{id}/dates (extra and blocked dates)
//
// IMPORTANT NOTES:
// - Static forms with antiforgery and the form guard (ADR-0019); the use cases check the right and the plan
// - Times typed as HH:mm, amounts with a dot
// =========================================================
public static class OperationsDoorPickupEndpoints
{
    private const string Base = "/settings/door-pickup";

    public static IEndpointRouteBuilder MapOperationsDoorPickupEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet(Base, async (HttpContext http, string? done, GetOperationsDoorPickupSettingsUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await SettingsAsync(http, null, done == "1" ? texts["ui.staff.done.saved"].Value : null, get, brand, errors));

        staff.MapPost(Base, async (HttpContext http, SaveOperationsDoorPickupSettingsUseCase save, GetOperationsDoorPickupSettingsUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            SaveOperationsDoorPickupSettingsResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http),
                new SaveOperationsDoorPickupSettingsRequest { Offered = form["offered"].ToString() == "true", CashAtDoor = form["cashAtDoor"].ToString() == "true" }, http.RequestAborted);
            return response.Succeeded ? Results.Redirect("/staff" + Base + "?done=1") : await SettingsAsync(http, response.Error, null, get, brand, errors);
        });

        staff.MapGet(Base + "/areas/new", (HttpContext http, GetOperationsCollectionAreaUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
            AreaAsync(http, null, null, null, get, brand, errors));

        staff.MapGet(Base + "/areas/{areaId:guid}", (HttpContext http, Guid areaId, string? done, GetOperationsCollectionAreaUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
            AreaAsync(http, areaId, null, done == "1" ? texts["ui.staff.done.saved"].Value : null, get, brand, errors));

        staff.MapPost(Base + "/areas", (HttpContext http, SaveOperationsCollectionAreaUseCase save, GetOperationsCollectionAreaUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) => SaveAsync(http, null, save, get, brand, errors));

        staff.MapPost(Base + "/areas/{areaId:guid}", (HttpContext http, Guid areaId, SaveOperationsCollectionAreaUseCase save, GetOperationsCollectionAreaUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) => SaveAsync(http, areaId, save, get, brand, errors));

        staff.MapPost(Base + "/areas/{areaId:guid}/dates", async (HttpContext http, Guid areaId, ChangeOperationsCollectionAreaDateUseCase change, GetOperationsCollectionAreaUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            string kind = form["kind"].ToString();

            if (!DateOnly.TryParseExact(form["date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date) || kind is not ("extra" or "blocked" or "remove"))
            {
                return await AreaAsync(http, areaId, OperationsCollectionErrors.DateInvalid, null, get, brand, errors);
            }

            ChangeOperationsCollectionAreaDateResponse response = await change.ExecuteAsync(OperationsCurrentUser.Context(http), new ChangeOperationsCollectionAreaDateRequest
            {
                AreaId = areaId,
                Date = date,
                Open = kind == "remove" ? null : kind == "extra"
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff" + Base + "/areas/" + areaId + "?done=1")
                : await AreaAsync(http, areaId, response.Error, null, get, brand, errors);
        });

        return endpoints;
    }

    private static async Task<IResult> SaveAsync(HttpContext http, Guid? areaId, SaveOperationsCollectionAreaUseCase save, GetOperationsCollectionAreaUseCase get,
        GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
        OperationsCollectionWeekdays days = OperationsCollectionWeekdays.None;

        foreach (string? value in form["weekdays"])
        {
            if (Enum.TryParse(value, false, out OperationsCollectionWeekdays day) && OperationsCollectionWeekdaysOf.Week.Contains(day))
            {
                days |= day;
            }
        }

        if (!Time(form["from"], out TimeOnly from) || !Time(form["to"], out TimeOnly to) || !Time(form["cutoffTime"], out TimeOnly cutoffTime))
        {
            return await AreaAsync(http, areaId, OperationsCollectionErrors.WindowInvalid, null, get, brand, errors);
        }

        if (!int.TryParse(form["cutoffDays"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int cutoffDays))
        {
            return await AreaAsync(http, areaId, OperationsCollectionErrors.CutoffInvalid, null, get, brand, errors);
        }

        if (!Number(form["capacity"], out int? capacity))
        {
            return await AreaAsync(http, areaId, OperationsCollectionErrors.CapacityInvalid, null, get, brand, errors);
        }

        if (!Enum.TryParse(form["fee"].ToString(), false, out OperationsCollectionFee fee) || !Enum.IsDefined(fee) || !Amount(form["amount"], out decimal? amount)
            || !Amount(form["missed"], out decimal? missed) || !Number(form["freeFrom"], out int? freeFrom))
        {
            return await AreaAsync(http, areaId, OperationsCollectionErrors.FeeInvalid, null, get, brand, errors);
        }

        bool charged = fee != OperationsCollectionFee.Free;
        Guid warehouseId = Guid.TryParse(form["warehouse"].ToString(), out Guid chosen) ? chosen : Guid.Empty;
        SaveOperationsCollectionAreaResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http), new SaveOperationsCollectionAreaRequest
        {
            AreaId = areaId,
            Active = areaId is null || form["active"].ToString() == "true",
            Terms = new OperationsCollectionAreaTerms(
                form["name"].ToString(),
                warehouseId,
                Split(form["postal"].ToString(), [',', ';', '\n', '\r']),
                Split(form["cities"].ToString(), ['\n', '\r']),
                days,
                from,
                to,
                cutoffDays,
                cutoffTime,
                capacity,
                fee,
                charged ? amount ?? 0m : 0m,
                charged ? freeFrom : null,
                missed)
        }, http.RequestAborted);

        return response.Succeeded
            ? Results.Redirect("/staff" + Base + "/areas/" + response.AreaId + "?done=1")
            : await AreaAsync(http, areaId, response.Error, null, get, brand, errors);
    }

    private static async Task<IResult> SettingsAsync(HttpContext http, Error? error, string? info, GetOperationsDoorPickupSettingsUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsDoorPickupSettingsResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsDoorPickupSettingsRequest(), http.RequestAborted);

        // Not in the plan: the page does not exist for this company (its menu item is hidden too).
        if (!response.Succeeded && response.Error == OperationsCommonErrors.NotInPlan)
        {
            return Results.NotFound();
        }

        return OperationsStaffResults.Page<DoorPickupSettingsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Offered,
            response.Areas,
            response.CanEdit,
            response.CurrencyCode,
            response.CashAtDoor,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    private static async Task<IResult> AreaAsync(HttpContext http, Guid? areaId, Error? error, string? info, GetOperationsCollectionAreaUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsCollectionAreaResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsCollectionAreaRequest { AreaId = areaId }, http.RequestAborted);

        if (!response.Succeeded && (response.Error == OperationsCommonErrors.NotInPlan || response.Error == OperationsCollectionErrors.NotFound))
        {
            return Results.NotFound();
        }

        return OperationsStaffResults.Page<CollectionAreaPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Area,
            response.Warehouses,
            response.CanEdit,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    private static IReadOnlyList<string> Split(string text, char[] separators) =>
        text.Split(separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(500).ToList();

    private static bool Time(string? text, out TimeOnly time) =>
        TimeOnly.TryParseExact(text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

    // A whole number, or nothing.
    private static bool Number(string? text, out int? number)
    {
        number = null;

        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        {
            return false;
        }

        number = value;
        return true;
    }

    // An amount typed with a dot, or nothing.
    private static bool Amount(string? text, out decimal? amount)
    {
        amount = null;

        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        if (!decimal.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
        {
            return false;
        }

        amount = value;
        return true;
    }
}
