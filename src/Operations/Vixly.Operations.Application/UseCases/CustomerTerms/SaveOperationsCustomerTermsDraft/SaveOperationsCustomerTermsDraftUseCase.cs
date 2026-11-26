using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.SaveOperationsCustomerTermsDraft;

// =========================================================
// FILE: SaveOperationsCustomerTermsDraftUseCase.cs
//
// PURPOSE:
// Saves a draft of the terms or privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused
// - A published version is never changed; the date may not be in the past
// =========================================================
public sealed class SaveOperationsCustomerTermsDraftUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsCustomerTermsDraftUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, IOperationsSettingsRepository settings, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsCustomerTermsDraftResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsCustomerTermsDraftRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return SaveOperationsCustomerTermsDraftResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return SaveOperationsCustomerTermsDraftResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<OperationsCustomerTermsDocument> all = await _terms.ListAsync(cancellationToken);

        if (await _terms.GetAsync(request.DocumentId, cancellationToken) is not { } document)
        {
            return SaveOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        if (all.Any(item => item.Id != document.Id && item.Kind == document.Kind && string.Equals(item.Version, request.Version?.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return SaveOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.VersionTaken);
        }

        string? zone = (await _settings.FindAsync(cancellationToken))?.TimeZone;
        DateTimeOffset? effective = request.EffectiveDate is { } day ? Vixly.Operations.Domain.Locations.OperationsTimeZones.StartOfDay(day, zone) : null;

        if (request.EffectiveDate is { } chosen && chosen < Vixly.Operations.Domain.Locations.OperationsTimeZones.Today(utcNow, zone))
        {
            return SaveOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.EffectiveInvalid);
        }

        try
        {
            document.ChangeDraft(request.Version, request.AcceptanceRequired, effective, utcNow);
            document.ChangeText(request.Language, request.Body, request.Summary, utcNow);
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return SaveOperationsCustomerTermsDraftResponse.Failure(exception.Error);
        }

        _audit.Record(access.User.Id, "ops.customer_terms.draft_saved", nameof(OperationsCustomerTermsDocument), document.Id, after: new { version = document.Version, language = request.Language });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return SaveOperationsCustomerTermsDraftResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return SaveOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.VersionTaken);
    }
}
