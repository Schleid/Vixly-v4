using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.Credit.GetOperationsCreditContract;
using Vixly.Operations.Application.UseCases.Credit.GetOperationsCreditDocument;
using Vixly.Operations.Application.UseCases.Credit.UploadOperationsCreditContract;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Credit;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsCreditContractEndpoints.cs
//
// PURPOSE:
// The company's credit contract (credit accounts, owner, 2026-11-11, section 8): its versions, uploading a new one, the PDFs and a customer's signed copy.
//
// RESPONSIBILITIES:
// - /staff/credit/contract: the versions, the upload form, the sample contracts
// - /staff/credit/contract/{id}/{language}: a version's PDF; /staff/credit/customers/{id}/signed: the signed copy
//
// IMPORTANT NOTES:
// - Static forms with antiforgery and the form guard (ADR-0019); the use cases check every permission
// - Up to 10 MB per file, three files
// =========================================================
public static class OperationsCreditContractEndpoints
{
    private const long MaxUploadBytes = 3L * OperationsCreditContract.MaxBytes + (64 * 1024);

    public static IEndpointRouteBuilder MapOperationsCreditContractEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/credit/contract", async (HttpContext http, string? done, GetOperationsCreditContractUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await PageAsync(http, null, done is null ? null : texts["ui.contract.done"].Value, get, brand, errors));

        staff.MapPost("/credit/contract", async (HttpContext http, UploadOperationsCreditContractUseCase upload, GetOperationsCreditContractUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            IFormCollection form;

            try
            {
                form = await http.Request.ReadFormAsync(http.RequestAborted);
            }
            catch (Exception exception) when (exception is InvalidDataException or BadHttpRequestException)
            {
                return await PageAsync(http, OperationsCreditErrors.ContractFileInvalid, null, get, brand, errors);
            }

            async Task<byte[]?> ReadAsync(string name)
            {
                if (form.Files.GetFile(name) is not { Length: > 0 } file)
                {
                    return null;
                }

                if (file.Length > OperationsCreditContract.MaxBytes)
                {
                    return Array.Empty<byte>();
                }

                using MemoryStream buffer = new((int)file.Length);
                await file.CopyToAsync(buffer, http.RequestAborted);
                return buffer.ToArray();
            }

            UploadOperationsCreditContractResponse response = await upload.ExecuteAsync(OperationsCurrentUser.Context(http), new UploadOperationsCreditContractRequest
            {
                FileEn = await ReadAsync("file_en"),
                FileFr = await ReadAsync("file_fr"),
                FileEs = await ReadAsync("file_es"),
                AskEveryone = form["askEveryone"] == "true",
                PortalSlug = OperationsStaffResults.PortalSlug(http)
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/credit/contract?done=1")
                : OperationsStaffEndpoints.StepUp(response.Error, "/staff/credit/contract") ?? await PageAsync(http, response.Error, null, get, brand, errors);
        }).WithFormOptions(multipartBodyLengthLimit: MaxUploadBytes);

        staff.MapGet("/credit/contract/{contractId:guid}/{language}", async (HttpContext http, Guid contractId, string language, GetOperationsCreditDocumentUseCase get) =>
            Pdf(http, await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsCreditDocumentRequest { ContractId = contractId, Language = language }, http.RequestAborted)));

        staff.MapGet("/credit/customers/{customerId:guid}/signed", async (HttpContext http, Guid customerId, GetOperationsCreditDocumentUseCase get) =>
            Pdf(http, await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsCreditDocumentRequest { CustomerId = customerId }, http.RequestAborted)));

        return endpoints;
    }

    private static IResult Pdf(HttpContext http, GetOperationsCreditDocumentResponse response)
    {
        if (!response.Succeeded)
        {
            return Results.NotFound();
        }

        http.Response.Headers.ContentSecurityPolicy = "default-src 'none'; sandbox";
        return OperationsStaffResults.File(http, response.Content, "application/pdf", response.FileName);
    }

    private static async Task<IResult> PageAsync(HttpContext http, Error? error, string? info, GetOperationsCreditContractUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsCreditContractResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsCreditContractRequest(), http.RequestAborted);

        if (!response.Succeeded)
        {
            return Results.Forbid();
        }

        return OperationsStaffResults.Page<CreditContractPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Versions,
            Error = errors.Describe(error),
            Info = info
        });
    }
}
