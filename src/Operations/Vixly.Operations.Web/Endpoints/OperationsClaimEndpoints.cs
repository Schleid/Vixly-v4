using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.Claims.AttachOperationsClaimFile;
using Vixly.Operations.Application.UseCases.Claims.ChangeOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.DecideOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.GetOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.GetOperationsClaimFile;
using Vixly.Operations.Application.UseCases.Claims.ListOperationsClaims;
using Vixly.Operations.Application.UseCases.Claims.OpenOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery;
using Vixly.Operations.Application.UseCases.Claims.SettleOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.WriteOperationsClaimEntry;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Claims;
using Vixly.Operations.Web.Hosting;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsClaimEndpoints.cs
//
// PURPOSE:
// The claims desk for staff (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - /staff/claims: the claims at the person's warehouses by step, and "Open a claim"
// - /staff/claims/{id}: the case: what Vixly knows, the cover found, the steps, the decision, the settlement, the recoveries, messages and notes, evidence
// - /staff/claims/{id}/files/{fileId}: an evidence file, as a download
//
// IMPORTANT NOTES:
// - Forms with antiforgery and the form guard (ADR-0019); the use cases check the right (ops.claims.handle at the claim's warehouse)
// - Amounts are plain numbers with a dot; a form that cannot be read shows the amount rule, never an error page
// =========================================================
public static class OperationsClaimEndpoints
{
    private const int MaxFileBytes = 10 * 1024 * 1024;

    private static readonly string[] Done = { "opened", "saved", "decided", "approved", "settled", "written", "file", "recovery", "closed" };

    public static IEndpointRouteBuilder MapOperationsClaimEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff/claims").RequireAuthorization().RequireFormToken();

        // Claims step 3 (owner, 2026-11-08): ?open= and ?about= fill in the open form (from a damage or claim ticket).
        staff.MapGet("/", async (HttpContext http, string? group, Guid? warehouse, int? page, ListOperationsClaimsUseCase list, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) => await DeskAsync(http, group, warehouse, page ?? 1, null, list, brand, errors));

        staff.MapPost("/", async (HttpContext http, [FromForm] string? number, [FromForm] string? kind, [FromForm] string? foundOn, [FromForm] string? amount,
            [FromForm] string? description, [FromForm] bool? companyOwn, [FromForm] string? key, OpenOperationsClaimUseCase open, ListOperationsClaimsUseCase list,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            if (!OperationsChargesEndpoints.Choice(kind, out OperationsClaimKind chosen) || !OperationsChargesEndpoints.Amounts(out decimal?[] amounts, amount) || !Day(foundOn, out DateOnly? found))
            {
                return await DeskAsync(http, null, null, 1, OperationsClaimErrors.DetailsInvalid, list, brand, errors);
            }

            OpenOperationsClaimResponse response = await open.ExecuteAsync(OperationsCurrentUser.Context(http), new OpenOperationsClaimRequest
            {
                Number = number, Kind = chosen, FoundOn = found, AmountClaimed = amounts[0], Description = description, CompanyOwn = companyOwn == true, CommandKey = key
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/claims/" + response.ClaimId + "?done=opened")
                : await DeskAsync(http, null, null, 1, response.Error, list, brand, errors);
        });

        staff.MapGet("/{claimId:guid}", async (HttpContext http, Guid claimId, string? done, GetOperationsClaimUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> text) =>
            await CaseAsync(http, claimId, null, Done.Contains(done) ? text["ui.claims.done." + done].Value : null, get, brand, errors));

        // The steps before the decision, the assessment, filing with the insurer, closing.
        staff.MapPost("/{claimId:guid}/change", async (HttpContext http, Guid claimId, [FromForm] string? action, [FromForm] string? reference, [FromForm] string? adjuster,
            [FromForm] string? responsibility, [FromForm] string? note, [FromForm] string? reserve, [FromForm] string? coverNote, [FromForm] string? key, ChangeOperationsClaimUseCase change,
            GetOperationsClaimUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            OperationsClaimResponsibility who = Enum.TryParse(responsibility, ignoreCase: false, out OperationsClaimResponsibility parsed) && Enum.IsDefined(parsed) ? parsed : OperationsClaimResponsibility.NotKnown;

            if (!OperationsChargesEndpoints.Amounts(out decimal?[] amounts, reserve))
            {
                return await CaseAsync(http, claimId, OperationsClaimErrors.AmountInvalid, null, get, brand, errors);
            }

            ChangeOperationsClaimResponse response = await change.ExecuteAsync(OperationsCurrentUser.Context(http), new ChangeOperationsClaimRequest
            {
                ClaimId = claimId, Action = action ?? string.Empty, Reference = reference, Adjuster = adjuster, Responsibility = who, Note = note, Reserve = amounts[0],
                CoverNote = coverNote, CommandKey = key
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/claims/" + claimId + "?done=" + (action == "close" ? "closed" : "saved"))
                : await CaseAsync(http, claimId, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/{claimId:guid}/decide", async (HttpContext http, Guid claimId, [FromForm] string? outcome, [FromForm] string? deductible, [FromForm] string? reduction,
            [FromForm] string? offered, [FromForm] string? reason, [FromForm] string? key, DecideOperationsClaimUseCase decide, GetOperationsClaimUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            if (!OperationsChargesEndpoints.Choice(outcome, out OperationsClaimOutcome chosen) || !OperationsChargesEndpoints.Amounts(out decimal?[] amounts, deductible, reduction, offered))
            {
                return await CaseAsync(http, claimId, OperationsClaimErrors.AmountInvalid, null, get, brand, errors);
            }

            DecideOperationsClaimResponse response = await decide.ExecuteAsync(OperationsCurrentUser.Context(http), new DecideOperationsClaimRequest
            {
                ClaimId = claimId, Outcome = chosen, Deductible = amounts[0], Reduction = amounts[1], Offered = amounts[2], Reason = reason, CommandKey = key,
                PortalSlug = OperationsStaffResults.PortalSlug(http)
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/claims/" + claimId + "?done=decided")
                : await CaseAsync(http, claimId, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/{claimId:guid}/settle", async (HttpContext http, Guid claimId, [FromForm] bool? approve, [FromForm] string? method, [FromForm] string? amount,
            [FromForm] string? reference, [FromForm] string? key, SettleOperationsClaimUseCase settle, GetOperationsClaimUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            bool approving = approve == true;
            OperationsClaimSettlementMethod chosen = OperationsClaimSettlementMethod.CreditOnAccount;

            if (!approving && (!OperationsChargesEndpoints.Choice(method, out chosen) || !OperationsChargesEndpoints.Amounts(out decimal?[] typed, amount) || typed[0] is null))
            {
                return await CaseAsync(http, claimId, OperationsClaimErrors.AmountInvalid, null, get, brand, errors);
            }

            SettleOperationsClaimResponse response = await settle.ExecuteAsync(OperationsCurrentUser.Context(http), new SettleOperationsClaimRequest
            {
                ClaimId = claimId, Approve = approving, Method = chosen, Amount = approving ? 0m : Vixly.Operations.Application.Charges.OperationsPriceText.Number(amount) ?? 0m,
                Reference = reference, CommandKey = key
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/claims/" + claimId + "?done=" + (approving ? "approved" : "settled"))
                : await CaseAsync(http, claimId, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/{claimId:guid}/write", async (HttpContext http, Guid claimId, [FromForm] bool? message, [FromForm] string? text, [FromForm] string? key,
            WriteOperationsClaimEntryUseCase write, GetOperationsClaimUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            WriteOperationsClaimEntryResponse response = await write.ExecuteAsync(OperationsCurrentUser.Context(http),
                new WriteOperationsClaimEntryRequest { ClaimId = claimId, Message = message == true, Text = text, CommandKey = key, PortalSlug = OperationsStaffResults.PortalSlug(http) }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/claims/" + claimId + "?done=written#history")
                : await CaseAsync(http, claimId, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/{claimId:guid}/files", async (HttpContext http, Guid claimId, AttachOperationsClaimFileUseCase attach, GetOperationsClaimUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            IFormCollection form;

            // A file above the form limit fails while the form is read: staff see the size rule, not an error page.
            try
            {
                form = await http.Request.ReadFormAsync(http.RequestAborted);
            }
            catch (Exception exception) when (exception is InvalidDataException or BadHttpRequestException)
            {
                return await CaseAsync(http, claimId, OperationsClaimErrors.FileInvalid, null, get, brand, errors);
            }

            if (form.Files.GetFile("file") is not { Length: > 0 and <= MaxFileBytes } file)
            {
                return await CaseAsync(http, claimId, OperationsClaimErrors.FileInvalid, null, get, brand, errors);
            }

            using MemoryStream buffer = new((int)file.Length);
            await file.CopyToAsync(buffer, http.RequestAborted);
            AttachOperationsClaimFileResponse response = await attach.ExecuteAsync(OperationsCurrentUser.Context(http), new AttachOperationsClaimFileRequest
            {
                ClaimId = claimId, Content = buffer.ToArray(), FileName = file.FileName, CommandKey = form["key"].ToString()
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/claims/" + claimId + "?done=file#evidence")
                : await CaseAsync(http, claimId, response.Error, null, get, brand, errors);
        }).WithFormOptions(multipartBodyLengthLimit: MaxFileBytes + (1024 * 1024));

        staff.MapGet("/{claimId:guid}/files/{fileId:guid}", async (HttpContext http, Guid claimId, Guid fileId, GetOperationsClaimFileUseCase get) =>
        {
            GetOperationsClaimFileResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsClaimFileRequest { ClaimId = claimId, FileId = fileId },
                http.RequestAborted);

            if (!response.Succeeded)
            {
                return Results.NotFound();
            }

            // The customer's file: a download, never run as a page of this site (as the documents answering holds).
            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            http.Response.Headers.ContentSecurityPolicy = "default-src 'none'; sandbox";
            return Results.File(response.Content, response.ContentType, response.Name);
        });

        // A claim the company makes on the case, the ones Vixly proposes, or where one stands.
        staff.MapPost("/{claimId:guid}/recoveries", async (HttpContext http, Guid claimId, [FromForm] bool? propose, [FromForm] string? recovery, [FromForm] string? party,
            [FromForm] string? policy, [FromForm] string? name, [FromForm] string? reference, [FromForm] string? asked, [FromForm] string? noticeBy, [FromForm] string? status,
            [FromForm] string? received, [FromForm] bool? pursued, [FromForm] string? key, SaveOperationsClaimRecoveryUseCase save, GetOperationsClaimUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            Guid? recoveryId = OperationsChargesEndpoints.Id(recovery);
            OperationsChargesEndpoints.Choice(party, out OperationsClaimRecoveryParty chosenParty);
            OperationsClaimRecoveryStatus chosenStatus = OperationsChargesEndpoints.Choice(status, out OperationsClaimRecoveryStatus parsedStatus) ? parsedStatus : OperationsClaimRecoveryStatus.Open;

            if (!OperationsChargesEndpoints.Amounts(out decimal?[] amounts, asked, received) || !Day(noticeBy, out DateOnly? notice))
            {
                return await CaseAsync(http, claimId, OperationsClaimErrors.AmountInvalid, null, get, brand, errors);
            }

            SaveOperationsClaimRecoveryResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http), new SaveOperationsClaimRecoveryRequest
            {
                ClaimId = claimId, Propose = propose == true, RecoveryId = recoveryId, Party = chosenParty, PolicyId = OperationsChargesEndpoints.Id(policy), PartyName = name,
                Reference = reference, Asked = amounts[0] ?? 0m, NoticeBy = notice, Status = chosenStatus, Received = amounts[1] ?? 0m, PursuedByInsurer = pursued == true, CommandKey = key
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/claims/" + claimId + "?done=recovery#recoveries")
                : await CaseAsync(http, claimId, response.Error, null, get, brand, errors);
        });

        return endpoints;
    }

    // A date as the date field sends it (yyyy-MM-dd); empty is none; anything else cannot be read.
    internal static bool Day(string? value, out DateOnly? day)
    {
        day = null;

        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        bool read = DateOnly.TryParseExact(value.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly parsed);
        day = read ? parsed : null;
        return read;
    }

    private static async Task<IResult> DeskAsync(HttpContext http, string? group, Guid? warehouse, int page, Error? error, ListOperationsClaimsUseCase list,
        GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        ListOperationsClaimsResponse response = await list.ExecuteAsync(OperationsCurrentUser.Context(http),
            new ListOperationsClaimsRequest { Group = group, WarehouseId = warehouse, Page = Math.Max(page, 1) }, http.RequestAborted);

        if (!response.Succeeded && error is null)
        {
            return OperationsStaffResults.Page<ClaimsPage>(http, new { Company = await OperationsStaffResults.CompanyAsync(http, brand), Refused = true, Error = errors.Describe(response.Error) });
        }

        return OperationsStaffResults.Page<ClaimsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            Claims = response.Items,
            TotalCount = response.TotalCount,
            Warehouses = response.Warehouses,
            Customers = response.Customers,
            ApprovalLimit = response.ApprovalLimit,
            Group = Vixly.Operations.Application.Claims.OperationsClaimFilter.Groups.Contains(group ?? string.Empty) ? group! : Vixly.Operations.Application.Claims.OperationsClaimFilter.Open,
            Warehouse = warehouse,
            PageNumber = Math.Max(page, 1),
            OpenNumber = Prefill(http.Request.Query["open"].ToString(), 60),
            OpenAbout = Prefill(http.Request.Query["about"].ToString(), Vixly.Operations.Domain.Claims.OperationsClaimLimits.TextMaxLength),
            Error = errors.Describe(error ?? response.Error)
        });
    }

    // A value to fill in, as long as the form takes; the form shows it as text only.
    private static string? Prefill(string value, int maxLength) => string.IsNullOrWhiteSpace(value) ? null : value.Length > maxLength ? value[..maxLength] : value;

    private static async Task<IResult> CaseAsync(HttpContext http, Guid claimId, Error? error, string? info, GetOperationsClaimUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsClaimResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsClaimRequest { ClaimId = claimId }, http.RequestAborted);

        if (!response.Succeeded)
        {
            return Results.NotFound();
        }

        return OperationsStaffResults.Page<ClaimPage>(http, new { Company = await OperationsStaffResults.CompanyAsync(http, brand), Case = response, Error = errors.Describe(error), Info = info });
    }
}
