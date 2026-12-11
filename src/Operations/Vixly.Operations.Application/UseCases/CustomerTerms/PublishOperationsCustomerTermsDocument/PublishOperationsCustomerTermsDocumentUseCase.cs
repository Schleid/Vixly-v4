using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.PublishOperationsCustomerTermsDocument;

// =========================================================
// FILE: PublishOperationsCustomerTermsDocumentUseCase.cs
//
// PURPOSE:
// Publishes a draft: it takes effect on its date, or now (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused
// - English must be written and no [[ … ]] point left open; the version is in the activity history
// =========================================================
public sealed class PublishOperationsCustomerTermsDocumentUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    private readonly IOperationsSettingsRepository _settings;

    public PublishOperationsCustomerTermsDocumentUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider, IOperationsSettingsRepository settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<PublishOperationsCustomerTermsDocumentResponse> ExecuteAsync(OperationsAuthorizationContext context, PublishOperationsCustomerTermsDocumentRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return PublishOperationsCustomerTermsDocumentResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return PublishOperationsCustomerTermsDocumentResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _terms.GetAsync(request.DocumentId, cancellationToken) is not { } document)
        {
            return PublishOperationsCustomerTermsDocumentResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        try
        {
            document.Publish(access.User.Id, _timeProvider.GetUtcNow(), request.EmailCustomers);
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return PublishOperationsCustomerTermsDocumentResponse.Failure(exception.Error);
        }

        // Owner, 2026-12-03 (legal package 7b): the Zelle terms in effect are what the payment panels, the screen and the portal show.
        if (document.Kind == OperationsCustomerTermsKind.ZelleTerms)
        {
            Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);

            if (settings is null)
            {
                settings = Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(document.TenantId, _timeProvider.GetUtcNow());
                _settings.Add(settings);
            }

            settings.UseZelleTerms(document.BodyEn, document.BodyFr, document.BodyEs, _timeProvider.GetUtcNow());
        }

        _audit.Record(access.User.Id, "ops.customer_terms.published", nameof(OperationsCustomerTermsDocument), document.Id,
            after: new { kind = document.Kind.ToString(), version = document.Version, effective = document.EffectiveUtc, acceptance = document.NeedsAcceptance, email = document.EmailCustomers });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return PublishOperationsCustomerTermsDocumentResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return PublishOperationsCustomerTermsDocumentResponse.Failure(OperationsCustomerTermsErrors.NotDraft);
    }
}
