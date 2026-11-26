using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsEvidence;
using Vixly.Operations.Application.UseCases.CustomerTerms.RecordOperationsCustomerTermsAcceptance;
using Vixly.Operations.Application.UseCases.Counter.GetOperationsCounterCustomer;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Security;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsCustomerTermsCounterEndpoints.cs
//
// PURPOSE:
// The counter records a customer's acceptance of the company's terms (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - POST the signature drawn on the screen, or the scanned paper; GET the proof back
//
// IMPORTANT NOTES:
// - Recording: those who serve the counter; reading the proof: those who may see the customer's acceptance (the use cases check it)
// - Static forms with antiforgery and the form guard (ADR-0019)
// - The proof is sent as a download with no-store and nosniff
// =========================================================
public static class OperationsCustomerTermsCounterEndpoints
{
    public static IEndpointRouteBuilder MapOperationsCustomerTermsCounterEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapPost("/counter/customers/{customerId:guid}/terms", async (HttpContext http, Guid customerId, [FromForm] Guid? documentId, [FromForm] string? signature,
            RecordOperationsCustomerTermsAcceptanceUseCase record, GetOperationsCounterCustomerUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            const string prefix = "data:image/png;base64,";
            byte[]? image = null;

            if (signature is { Length: > 0 and < 300_000 } && signature.StartsWith(prefix, StringComparison.Ordinal))
            {
                try
                {
                    image = Convert.FromBase64String(signature[prefix.Length..]);
                }
                catch (FormatException)
                {
                    image = null;
                }
            }

            return await RecordAsync(http, customerId, documentId, false, image, record, get, brand, errors);
        });

        staff.MapPost("/counter/customers/{customerId:guid}/terms/paper", async (HttpContext http, Guid customerId, [FromForm] Guid? documentId, IFormFile? scan,
            RecordOperationsCustomerTermsAcceptanceUseCase record, GetOperationsCounterCustomerUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            byte[]? content = null;

            if (scan is { Length: > 0 and <= Vixly.Operations.Application.CustomerTerms.OperationsCustomerTermsEvidence.ScanMaxBytes })
            {
                await using MemoryStream buffer = new();
                await scan.CopyToAsync(buffer, http.RequestAborted);
                content = buffer.ToArray();
            }

            return await RecordAsync(http, customerId, documentId, true, content, record, get, brand, errors);
        });

        staff.MapGet("/customers/{customerId:guid}/terms/{acceptanceId:guid}/proof", async (HttpContext http, Guid customerId, Guid acceptanceId,
            GetOperationsCustomerTermsEvidenceUseCase proof) =>
        {
            GetOperationsCustomerTermsEvidenceResponse response = await proof.ExecuteAsync(OperationsCurrentUser.Context(http),
                new GetOperationsCustomerTermsEvidenceRequest { CustomerId = customerId, AcceptanceId = acceptanceId }, http.RequestAborted);

            if (!response.Succeeded)
            {
                return Results.NotFound();
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(response.Content, response.ContentType, "terms-" + acceptanceId.ToString("N")[..8] + (response.ContentType switch
            {
                "application/pdf" => ".pdf",
                "image/jpeg" => ".jpg",
                _ => ".png"
            }));
        });

        return endpoints;
    }

    private static async Task<IResult> RecordAsync(HttpContext http, Guid customerId, Guid? documentId, bool onPaper, byte[]? evidence, RecordOperationsCustomerTermsAcceptanceUseCase record,
        GetOperationsCounterCustomerUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        RecordOperationsCustomerTermsAcceptanceResponse response = await record.ExecuteAsync(OperationsCurrentUser.Context(http), new RecordOperationsCustomerTermsAcceptanceRequest
        {
            CustomerId = customerId,
            DocumentId = documentId ?? Guid.Empty,
            OnPaper = onPaper,
            Evidence = evidence
        }, http.RequestAborted);

        return response.Succeeded
            ? Results.Redirect("/staff/counter/customers/" + customerId + "?done=terms")
            : await OperationsCounterEndpoints.CustomerAsync(http, customerId, response.Error, null, null, get, brand, errors);
    }
}
