using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Errors;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsLegalDesk.cs
//
// PURPOSE:
// What the company's legal use cases share (owner, 2026-12-03): rights, requests, the person's data, settings, audit and saving.
//
// RESPONSIBILITIES:
// - Check a right for the whole company, with the second factor when asked
// - Find a customer by code, email or phone
// - Read the answer period; save; record in the audit
//
// IMPORTANT NOTES:
// - Scoped; one per request
// =========================================================
public sealed class OperationsLegalDesk
{
    private readonly OperationsAccess _access;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public OperationsLegalDesk(OperationsAccess access, IOperationsDataRequestRepository requests, IOperationsPersonData person, IOperationsCustomerRepository customers,
        IOperationsSettingsRepository settings, IOperationsCustomerTermsRepository terms, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        Terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _access = access ?? throw new ArgumentNullException(nameof(access));
        Requests = requests ?? throw new ArgumentNullException(nameof(requests));
        Person = person ?? throw new ArgumentNullException(nameof(person));
        Customers = customers ?? throw new ArgumentNullException(nameof(customers));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public IOperationsDataRequestRepository Requests { get; }

    public IOperationsPersonData Person { get; }

    public IOperationsCustomerRepository Customers { get; }

    public IOperationsSettingsRepository Settings { get; }

    public IOperationsCustomerTermsRepository Terms { get; }

    public DateTimeOffset UtcNow => _timeProvider.GetUtcNow();

    public DateOnly Today => DateOnly.FromDateTime(UtcNow.UtcDateTime);

    public Task<(OperationsAccessView? View, Error? Refused)> RequireAsync(OperationsAuthorizationContext context, string permission, bool stepUp, CancellationToken cancellationToken) =>
        _access.RequireAsync(context, permission, stepUp, cancellationToken);

    // Either right opens the read pages: the lawyer (view) or whoever answers people (handle).
    public async Task<(OperationsAccessView? View, Error? Refused)> ReadAsync(OperationsAuthorizationContext context, CancellationToken cancellationToken)
    {
        (OperationsAccessView? view, Error? refused) = await _access.RequireAsync(context, Vixly.Operations.Domain.Access.OperationsPermissions.LegalView, false, cancellationToken);
        return refused is null || view is null ? (view, refused)
            : await _access.RequireAsync(context, Vixly.Operations.Domain.Access.OperationsPermissions.DataRequestsHandle, false, cancellationToken);
    }

    public async Task<OperationsCustomer?> FindCustomerAsync(string? text, CancellationToken cancellationToken)
    {
        string value = text?.Trim() ?? string.Empty;

        if (value.Length == 0)
        {
            return null;
        }

        if (await Customers.FindByCodeAsync(value, cancellationToken) is { } byCode)
        {
            return byCode;
        }

        if (EmailAddress.TryCreate(value, out EmailAddress? email) && await Customers.FindByEmailAsync(email!, cancellationToken) is { } byEmail)
        {
            return byEmail;
        }

        // A phone or a name: only when exactly one customer matches.
        IReadOnlyList<OperationsCustomer> found = await Customers.FindForCounterAsync(value, 2, cancellationToken);
        return found.Count == 1 ? found[0] : null;
    }

    public async Task<int> AnswerDaysAsync(CancellationToken cancellationToken) =>
        (await Settings.FindAsync(cancellationToken))?.DataRequestDays ?? OperationsLegalLimits.DefaultAnswerDays;

    public void Audit(Guid userId, string actionCode, Guid targetId, object? after = null) => _audit.Record(userId, actionCode, nameof(OperationsDataRequest), targetId, after: after);

    public async Task<bool> SaveAsync(CancellationToken cancellationToken)
    {
        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return true;
        }

        _unitOfWork.DiscardChanges();
        return false;
    }

    public void Discard() => _unitOfWork.DiscardChanges();
}
