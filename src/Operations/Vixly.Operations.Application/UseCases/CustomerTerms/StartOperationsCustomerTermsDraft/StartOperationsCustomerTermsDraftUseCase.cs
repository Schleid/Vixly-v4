using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.StartOperationsCustomerTermsDraft;

// =========================================================
// FILE: StartOperationsCustomerTermsDraftUseCase.cs
//
// PURPOSE:
// Starts a new version: from the template, from the version in effect, or blank (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused
// - One draft per kind at a time; a version label is used once per kind
// =========================================================
public sealed class StartOperationsCustomerTermsDraftUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly OperationsCustomerTermsStarter _starter;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public StartOperationsCustomerTermsDraftUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, OperationsCustomerTermsStarter starter, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _starter = starter ?? throw new ArgumentNullException(nameof(starter));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<StartOperationsCustomerTermsDraftResponse> ExecuteAsync(OperationsAuthorizationContext context, StartOperationsCustomerTermsDraftRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return StartOperationsCustomerTermsDraftResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return StartOperationsCustomerTermsDraftResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (!Enum.IsDefined(request.Kind) || !Enum.IsDefined(request.From))
        {
            return StartOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.KindInvalid);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<OperationsCustomerTermsDocument> all = await _terms.ListAsync(cancellationToken);

        if (all.Any(item => item.Kind == request.Kind && item.IsDraft))
        {
            return StartOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.DraftExists);
        }

        if (all.Any(item => item.Kind == request.Kind && string.Equals(item.Version, request.Version?.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return StartOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.VersionTaken);
        }

        OperationsCustomerTermsDocument draft;

        try
        {
            draft = OperationsCustomerTermsDocument.CreateDraft(context.RequiredTenantId, request.Kind, request.Version, access.User.Id, utcNow);

            if (request.From == OperationsCustomerTermsStart.Template)
            {
                foreach ((string language, string text) in await _starter.FillAsync(request.Kind, request.Website, cancellationToken))
                {
                    draft.ChangeText(language, text, null, utcNow);
                }
            }
            else if (request.From == OperationsCustomerTermsStart.Copy
                && (OperationsCustomerTermsStates.Current(all, request.Kind, utcNow) ?? all.FirstOrDefault(item => item.Kind == request.Kind && !item.IsDraft)) is { } source)
            {
                foreach (string language in new[] { "en", "fr", "es" }.Where(source.Has))
                {
                    draft.ChangeText(language, source.Body(language), null, utcNow);
                }
            }
        }
        catch (DomainException exception)
        {
            return StartOperationsCustomerTermsDraftResponse.Failure(exception.Error);
        }

        _terms.Add(draft);
        _audit.Record(access.User.Id, "ops.customer_terms.draft_started", nameof(OperationsCustomerTermsDocument), draft.Id, after: new { kind = draft.Kind.ToString(), version = draft.Version, from = request.From.ToString() });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return StartOperationsCustomerTermsDraftResponse.Success(draft.Id);
        }

        _unitOfWork.DiscardChanges();
        return StartOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.VersionTaken);
    }
}
