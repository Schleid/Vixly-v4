using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Domain.Customers;

namespace Vixly.Operations.Application.Customers;

// =========================================================
// FILE: OperationsCompanyAccounts.cs
//
// PURPOSE:
// The company's own account, made at company setup with the company phone (owner, 2026-11-05 C-1; 2026-11-08).
//
// RESPONSIBILITIES:
// - Make the account when the company has none, named after it, with the next customer code and the company phone
// - Keep its phone in step with the company profile
//
// IMPORTANT NOTES:
// - The caller saves; two makers at once make one (a unique index), so a failed save reads the account again
// - Companies set up before 2026-11-08 get theirs, or its phone, the first time someone who may send company shipments searches at the counter
// =========================================================
public sealed class OperationsCompanyAccounts
{
    public const string CreatedAction = "ops.customers.company_account_created";

    public const string PhoneAction = "ops.customers.company_account_phone";

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsBrandRepository _brands;

    private readonly OperationsNumbering _numbering;

    private readonly OperationsAuditTrail _audit;

    private readonly TimeProvider _timeProvider;

    public OperationsCompanyAccounts(
        IOperationsCustomerRepository customers,
        IOperationsBrandRepository brands,
        OperationsNumbering numbering,
        OperationsAuditTrail audit,
        TimeProvider timeProvider)
    {
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _numbering = numbering ?? throw new ArgumentNullException(nameof(numbering));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    // The company profile's phone, when the account exists; true when it changed (the caller saves). Never makes the account.
    public async Task<bool> FollowPhoneAsync(string? phone, Guid? actorUserId, CancellationToken cancellationToken)
    {
        if (await _customers.FindCompanyAccountAsync(cancellationToken) is not { } account || !account.FollowCompanyPhone(phone, _timeProvider.GetUtcNow()))
        {
            return false;
        }

        _audit.Record(actorUserId, PhoneAction, nameof(OperationsCustomer), account.Id, after: new { phone = account.Phone });
        return true;
    }

    // The account, made when missing (the brand name, else the given one); its phone follows the given one. Throws DomainException for an unusable name.
    public async Task<OperationsCustomer> EnsureAsync(Guid tenantId, string? companyName, string? phone, Guid? actorUserId, CancellationToken cancellationToken)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (await _customers.FindCompanyAccountAsync(cancellationToken) is { } account)
        {
            if (account.FollowCompanyPhone(phone, utcNow))
            {
                _audit.Record(actorUserId, PhoneAction, nameof(OperationsCustomer), account.Id, after: new { phone = account.Phone });
            }

            return account;
        }

        string name = (await _brands.FindDisplayNameAsync(cancellationToken)) ?? companyName ?? string.Empty;
        OperationsCustomer made = OperationsCustomer.CompanyAccount(tenantId, name, await _numbering.NextCustomerCodeAsync(cancellationToken), phone, utcNow);
        _customers.Add(made);
        _audit.Record(actorUserId, CreatedAction, nameof(OperationsCustomer), made.Id, after: new { code = made.Code, name = made.FullName, phone = made.Phone });
        return made;
    }
}
