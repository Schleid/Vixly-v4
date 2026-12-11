using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.EmployeeDiscounts.GetOperationsEmployeeDiscounts;
using Vixly.Operations.Application.UseCases.EmployeeDiscounts.SaveOperationsEmployeeDiscounts;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Settings;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsEmployeeDiscountEndpoints.cs
//
// PURPOSE:
// Settings → Employee discounts (owner, 2026-11-05, E-1 to E-3): on or off, the levels, and each employee's.
//
// RESPONSIBILITIES:
// - GET /staff/settings/employee-discounts and its one form post
//
// IMPORTANT NOTES:
// - Administrators only (ops.employee_discounts.manage, company-wide); the use cases check it
// - Static forms with antiforgery and the form guard (ADR-0019)
// =========================================================
public static class OperationsEmployeeDiscountEndpoints
{
    public static IEndpointRouteBuilder MapOperationsEmployeeDiscountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/settings/employee-discounts", async (HttpContext http, string? done, GetOperationsEmployeeDiscountsUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
            await PageAsync(http, null, done == "1" ? texts["ui.employee_discounts.saved"].Value : null, get, brand, errors));

        staff.MapPost("/settings/employee-discounts", async (HttpContext http, [FromForm] string? change, [FromForm] string? on, [FromForm] Guid? level, [FromForm] string? name,
            [FromForm] string? percent, [FromForm] string? cap, [FromForm] Guid? employee, [FromForm] string? customer, SaveOperationsEmployeeDiscountsUseCase save,
            GetOperationsEmployeeDiscountsUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            SaveOperationsEmployeeDiscountsResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http), new SaveOperationsEmployeeDiscountsRequest
            {
                Change = Enum.TryParse(change, false, out OperationsEmployeeDiscountChange parsed) && Enum.IsDefined(parsed) ? parsed : 0,
                On = on == "true",
                LevelId = level,
                Name = name,
                Percent = OperationsCounterEndpoints.Amount(percent) ?? -1m,
                MonthlyCap = OperationsCounterEndpoints.Amount(cap) ?? -1m,
                UserId = employee,
                CustomerCode = customer
            }, http.RequestAborted);
            return response.Succeeded ? Results.Redirect("/staff/settings/employee-discounts?done=1") : await PageAsync(http, response.Error, null, get, brand, errors);
        });

        return endpoints;
    }

    private static async Task<IResult> PageAsync(HttpContext http, Error? error, string? info, GetOperationsEmployeeDiscountsUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsEmployeeDiscountsResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsEmployeeDiscountsRequest(), http.RequestAborted);
        return OperationsStaffResults.Page<EmployeeDiscountsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Succeeded,
            response.On,
            response.Levels,
            response.Employees,
            response.Staff,
            response.CurrencyCode,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }
}
