using Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPayment;
using Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPaymentDesk;
using Vixly.Operations.Application.UseCases.Credit.ReceiveOperationsAccountPayment;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Web.Components.Cashier;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsAccountPaymentEndpoints.cs
//
// PURPOSE:
// Payments on a credit account at the cashier (credit accounts, owner, 2026-11-11, sections 4 and 5).
//
// RESPONSIBILITIES:
// - /staff/cashier/accounts/{customer}: the balance and the payment form; POST .../pay receives it
// - /staff/cashier/account-payments/{id}: the receipt; .../receipt: the PDF
//
// IMPORTANT NOTES:
// - Static forms with antiforgery and the form guard (ADR-0019)
// - The use cases check every permission
// =========================================================
public static class OperationsAccountPaymentEndpoints
{
    public static IEndpointRouteBuilder MapOperationsAccountPaymentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/cashier/accounts/{customerId:guid}", (HttpContext http, Guid customerId, GetOperationsAccountPaymentDeskUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) => DeskAsync(http, customerId, null, get, brand, errors));

        staff.MapPost("/cashier/accounts/{customerId:guid}/pay", async (HttpContext http, Guid customerId, ReceiveOperationsAccountPaymentUseCase receive,
            GetOperationsAccountPaymentDeskUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            List<OperationsTenderDraft> entered = OperationsCashierEndpoints.Tenders(form, false, lenient: true) ?? new List<OperationsTenderDraft>();

            if (OperationsCashierEndpoints.Tenders(form, withNewRow: true) is not { } tenders)
            {
                return await DeskAsync(http, customerId, OperationsPaymentErrors.AmountInvalid, get, brand, errors, entered);
            }

            ReceiveOperationsAccountPaymentResponse response = await receive.ExecuteAsync(OperationsCurrentUser.Context(http), new ReceiveOperationsAccountPaymentRequest
            {
                CustomerId = customerId,
                WarehouseId = Guid.TryParse(form["warehouse"], out Guid warehouse) ? warehouse : Guid.Empty,
                Tenders = tenders,
                ZelleTermsAccepted = form["zelleTerms"] == "true",
                RequestKey = Guid.TryParseExact(form["key"], "N", out Guid key) ? key : Guid.Empty,
                PortalSlug = OperationsStaffResults.PortalSlug(http)
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/cashier/account-payments/" + response.AccountPaymentId)
                : await DeskAsync(http, customerId, response.Error, get, brand, errors, entered);
        });

        staff.MapGet("/cashier/account-payments/{paymentId:guid}", async (HttpContext http, Guid paymentId, GetOperationsAccountPaymentUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            GetOperationsAccountPaymentResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsAccountPaymentRequest { AccountPaymentId = paymentId },
                http.RequestAborted);
            return OperationsStaffResults.Page<AccountPaymentPage>(http, new
            {
                Company = await OperationsStaffResults.CompanyAsync(http, brand),
                response.Receipt,
                Error = errors.Describe(response.Error)
            });
        });

        staff.MapGet("/cashier/account-payments/{paymentId:guid}/receipt", async (HttpContext http, Guid paymentId, GetOperationsAccountPaymentUseCase get) =>
        {
            GetOperationsAccountPaymentResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http),
                new GetOperationsAccountPaymentRequest { AccountPaymentId = paymentId, Pdf = true }, http.RequestAborted);
            return response is { Succeeded: true, Content: { } content } ? OperationsStaffResults.File(http, content, "application/pdf", response.FileName) : Results.NotFound();
        });

        return endpoints;
    }

    private static async Task<IResult> DeskAsync(HttpContext http, Guid customerId, Error? error, GetOperationsAccountPaymentDeskUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors, IReadOnlyList<OperationsTenderDraft>? entered = null)
    {
        GetOperationsAccountPaymentDeskResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsAccountPaymentDeskRequest { CustomerId = customerId },
            http.RequestAborted);

        if (!response.Succeeded)
        {
            return Results.NotFound();
        }

        return OperationsStaffResults.Page<AccountPaymentDeskPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            Desk = response,
            Error = errors.Describe(error),
            Entered = entered ?? Array.Empty<OperationsTenderDraft>()
        });
    }
}
