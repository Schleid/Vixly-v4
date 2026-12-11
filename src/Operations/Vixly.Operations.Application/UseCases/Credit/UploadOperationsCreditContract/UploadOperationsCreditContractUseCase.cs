using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.UploadOperationsCreditContract;

// =========================================================
// FILE: UploadOperationsCreditContractUseCase.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): upload a new version, a PDF per language.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customers.credit with the second check
// - Earlier versions are kept; a signed contract never changes
// =========================================================
public sealed class UploadOperationsCreditContractUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsCreditRepository _credit;

    private readonly OperationsCreditContracts _contracts;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public UploadOperationsCreditContractUseCase(OperationsAccess access, IOperationsCreditRepository credit, OperationsCreditContracts contracts, OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _contracts = contracts ?? throw new ArgumentNullException(nameof(contracts));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<UploadOperationsCreditContractResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        UploadOperationsCreditContractRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.CustomersCredit, true, cancellationToken);

        if (refused is not null)
        {
            return UploadOperationsCreditContractResponse.Failure(refused);
        }

        (string Language, byte[]? Content)[] files = { ("en", request.FileEn), ("fr", request.FileFr), ("es", request.FileEs) };

        // PDF only (owner, 2026-11-11): a real PDF that can be read, up to 10 MB each; at least one language.
        if (files.All(file => file.Content is null)
            || files.Any(file => file.Content is not null && (!OperationsCreditContract.LooksLikePdf(file.Content) || !_contracts.Pdf.IsReadable(file.Content))))
        {
            return UploadOperationsCreditContractResponse.Failure(OperationsCreditErrors.ContractFileInvalid);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Guid tenantId = context.RequiredTenantId;
        Dictionary<string, string> keys = new(StringComparer.Ordinal);

        foreach ((string language, byte[]? content) in files)
        {
            if (content is not null)
            {
                keys[language] = await _contracts.Files.SaveAsync(tenantId, OperationsCreditContracts.ContractArea, content, "application/pdf", cancellationToken);
            }
        }

        int version = ((await _credit.FindLatestContractAsync(cancellationToken))?.Version ?? 0) + 1;
        OperationsCreditContract contract = OperationsCreditContract.Upload(tenantId, version, keys.GetValueOrDefault("en"), keys.GetValueOrDefault("fr"), keys.GetValueOrDefault("es"),
            request.AskEveryone, access!.User.Id, utcNow);
        _credit.Add(contract);
        int asked = 0;

        if (request.AskEveryone)
        {
            foreach (OperationsCreditAccount account in await _credit.ListOpenAccountsAsync(10_000, cancellationToken))
            {
                if (!account.AwaitsSignature)
                {
                    account.RequestSignature(utcNow);
                    _contracts.Tell(tenantId, account, OperationsCreditSignatureNotice.Requested, null, request.PortalSlug);
                    asked++;
                }
            }
        }

        _audit.Record(access.User.Id, "ops.credit.contract_uploaded", nameof(OperationsCreditContract), contract.Id,
            after: new { version, languages = keys.Keys.ToArray(), askedEveryone = request.AskEveryone, asked });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return UploadOperationsCreditContractResponse.Success(version, asked);
        }

        // Not saved (two uploads at once): the files go too.
        foreach (string key in keys.Values)
        {
            await _contracts.Files.DeleteAsync(tenantId, key, cancellationToken);
        }

        _unitOfWork.DiscardChanges();
        return UploadOperationsCreditContractResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
