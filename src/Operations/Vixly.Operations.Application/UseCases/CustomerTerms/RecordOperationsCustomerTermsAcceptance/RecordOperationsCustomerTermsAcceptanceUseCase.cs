using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.RecordOperationsCustomerTermsAcceptance;

// =========================================================
// FILE: RecordOperationsCustomerTermsAcceptanceUseCase.cs
//
// PURPOSE:
// A customer accepts the company's terms at the counter: signed on screen, or on paper scanned (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Those who serve the counter; the version in effect only, once per customer
// - A signature is a small PNG; a scan a PDF, PNG or JPEG of 5 MB at most
// - The staff member is recorded with the acceptance
// =========================================================
public sealed class RecordOperationsCustomerTermsAcceptanceUseCase
{
    private readonly Vixly.Operations.Application.Counter.OperationsCounterDesk _desk;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public RecordOperationsCustomerTermsAcceptanceUseCase(Vixly.Operations.Application.Counter.OperationsCounterDesk desk, IOperationsCustomerTermsRepository terms, IOperationsCustomerRepository customers, IOperationsFileStore files, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<RecordOperationsCustomerTermsAcceptanceResponse> ExecuteAsync(OperationsAuthorizationContext context, RecordOperationsCustomerTermsAcceptanceRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? access, IReadOnlyList<Vixly.Operations.Domain.Locations.OperationsWarehouse> _, Error? refused) = await _desk.OpenAsync(context, cancellationToken);

        if (refused is not null)
        {
            return RecordOperationsCustomerTermsAcceptanceResponse.Failure(refused);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (await _customers.GetAsync(request.CustomerId, cancellationToken) is not { } customer)
        {
            return RecordOperationsCustomerTermsAcceptanceResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        if (await _terms.CurrentAsync(OperationsCustomerTermsKind.Terms, utcNow, cancellationToken) is not { NeedsAcceptance: true } terms || terms.Id != request.DocumentId)
        {
            return RecordOperationsCustomerTermsAcceptanceResponse.Failure(OperationsCustomerTermsErrors.NotInEffect);
        }

        if (await _terms.HasAcceptedAsync(customer.Id, terms.Id, cancellationToken))
        {
            return RecordOperationsCustomerTermsAcceptanceResponse.Failure(OperationsCustomerTermsErrors.AlreadyAccepted);
        }

        if (OperationsCustomerTermsEvidence.TypeOf(request.Evidence) is not { } type
            || (!request.OnPaper && type != "image/png")
            || request.Evidence!.Length > (request.OnPaper ? OperationsCustomerTermsEvidence.ScanMaxBytes : OperationsCustomerTermsEvidence.SignatureMaxBytes))
        {
            return RecordOperationsCustomerTermsAcceptanceResponse.Failure(OperationsCustomerTermsErrors.EvidenceInvalid);
        }

        string key = await _files.SaveAsync(customer.TenantId, "terms", request.Evidence!, type, cancellationToken);
        OperationsCustomerTermsAcceptance accepted;

        try
        {
            accepted = OperationsCustomerTermsAcceptance.ByStaff(customer.TenantId, customer.Id, terms, customer.PreferredLanguage.Value, request.OnPaper, access!.User.Id, key, utcNow);
        }
        catch (DomainException exception)
        {
            await _files.DeleteAsync(customer.TenantId, key, cancellationToken);
            return RecordOperationsCustomerTermsAcceptanceResponse.Failure(exception.Error);
        }

        _terms.Add(accepted);
        _audit.Record(access.User.Id, "ops.customer_terms.recorded", nameof(OperationsCustomerTermsAcceptance), accepted.Id,
            after: new { customer = customer.Id, version = terms.Version, source = accepted.Source.ToString() });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return RecordOperationsCustomerTermsAcceptanceResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        await _files.DeleteAsync(customer.TenantId, key, cancellationToken);
        return RecordOperationsCustomerTermsAcceptanceResponse.Failure(OperationsCustomerTermsErrors.AlreadyAccepted);
    }
}
