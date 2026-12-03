using Vixly.Operations.Application.Counter;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Counter.FindOperationsCounterCustomers;

// =========================================================
// FILE: FindOperationsCounterCustomersUseCase.cs
//
// PURPOSE:
// Finds a customer at the front-desk counter by phone, email or customer code (Slice 5C, C-5).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs ops.counter.serve somewhere; a name alone finds nobody (the owner: phone or email)
// - At most ten matches
// - Owner, 2026-11-08: someone who may send company shipments, typing the company phone, also finds the company's own account (first);
//   nobody else ever does. A company set up earlier gets its account, or its phone, from the company profile at that first search
// =========================================================
public sealed class FindOperationsCounterCustomersUseCase
{
    private readonly OperationsCounterDesk _desk;

    private readonly Vixly.Operations.Application.Customers.OperationsCustomerLookups _lookups;

    private readonly IOperationsCustomerRepository _customers;

    private readonly Vixly.Operations.Application.Customers.OperationsCompanyAccounts _companyAccounts;

    private readonly IOperationsPlatformClient _platform;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public FindOperationsCounterCustomersUseCase(
        OperationsCounterDesk desk,
        Vixly.Operations.Application.Customers.OperationsCustomerLookups lookups,
        IOperationsCustomerRepository customers,
        Vixly.Operations.Application.Customers.OperationsCompanyAccounts companyAccounts,
        IOperationsPlatformClient platform,
        IOperationsUnitOfWork unitOfWork)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _lookups = lookups ?? throw new ArgumentNullException(nameof(lookups));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _companyAccounts = companyAccounts ?? throw new ArgumentNullException(nameof(companyAccounts));
        _platform = platform ?? throw new ArgumentNullException(nameof(platform));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<FindOperationsCounterCustomersResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        FindOperationsCounterCustomersRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> counters, Error? refused) = await _desk.OpenAsync(context, cancellationToken);

        if (refused is not null)
        {
            return FindOperationsCounterCustomersResponse.Failure(refused);
        }

        string text = request.Query?.Trim() ?? string.Empty;
        bool company = counters.Any(counter => counter.IsOrigin
            && access!.CoversWarehouse(Vixly.Operations.Domain.Access.OperationsPermissions.CompanyShipmentsSend, counter.Id, counter.BranchId));

        if (text.Length == 0)
        {
            return FindOperationsCounterCustomersResponse.Success(Array.Empty<OperationsCounterCustomer>(), company);
        }

        // Owner, 2026-10-29: recorded, and limited per hour (design 4.4).
        (IReadOnlyList<OperationsCustomer> found, Error? limit) = await _lookups.FindAsync(access!, text, 10, cancellationToken);

        if (limit is not null)
        {
            return FindOperationsCounterCustomersResponse.Failure(limit);
        }

        List<OperationsCounterCustomer> customers = found.Select(OperationsCounterCustomer.Of).ToList();

        if (company && Phone(text) is { } digits && await CompanyAccountAsync(context.RequiredTenantId, access!.User.Id, cancellationToken) is { } account
            && account.Phone.EndsWith(digits, StringComparison.Ordinal))
        {
            customers.Insert(0, OperationsCounterCustomer.Of(account));
        }

        return FindOperationsCounterCustomersResponse.Success(customers, company);
    }

    // A phone typed: its digits, at least seven (the number in full or its end), as customers are found (the repository's rule); otherwise null.
    private static string? Phone(string typed)
    {
        string digits = new(typed.Where(char.IsAsciiDigit).ToArray());
        return digits.Length >= 7 && !typed.Contains('@', StringComparison.Ordinal) ? digits : null;
    }

    // The company's account with its phone; made or completed from the company profile when it has none (companies set up before 2026-11-08).
    private async Task<OperationsCustomer?> CompanyAccountAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        OperationsCustomer? account = await _customers.FindCompanyAccountAsync(cancellationToken);

        if (account is { Phone.Length: > 0 })
        {
            return account;
        }

        OperationsTenantAccount? profile;

        try
        {
            profile = await _platform.GetTenantAsync(tenantId, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Platform unreachable: customers are still found; the company phone works once it answers.
            return account;
        }

        if (string.IsNullOrWhiteSpace(profile?.CompanyPhone))
        {
            return account;
        }

        try
        {
            account = await _companyAccounts.EnsureAsync(tenantId, profile.DisplayName, profile.CompanyPhone, userId, cancellationToken);
        }
        catch (Vixly.Shared.Kernel.Domain.DomainException)
        {
            return null;
        }

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return account;
        }

        _unitOfWork.DiscardChanges();
        return await _customers.FindCompanyAccountAsync(cancellationToken);
    }
}
