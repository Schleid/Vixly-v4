using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.EmployeeDiscounts;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.EmployeeDiscounts;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.EmployeeDiscounts.GetOperationsEmployeeDiscounts;

// =========================================================
// FILE: GetOperationsEmployeeDiscountsUseCase.cs
//
// PURPOSE:
// The employee discounts page (owner, 2026-11-05, E-1 to E-3, E-6).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.employee_discounts.manage, company-wide only (E-1)
// =========================================================
public sealed class GetOperationsEmployeeDiscountsUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsEmployeeDiscountRepository _discounts;

    private readonly IOperationsUserRepository _users;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsSettingsRepository _settings;

    private readonly TimeProvider _timeProvider;

    public GetOperationsEmployeeDiscountsUseCase(OperationsOwnerCheck owner, IOperationsEmployeeDiscountRepository discounts, IOperationsUserRepository users,
        IOperationsCustomerRepository customers, IOperationsSettingsRepository settings, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _discounts = discounts ?? throw new ArgumentNullException(nameof(discounts));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsEmployeeDiscountsResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsEmployeeDiscountsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsEmployeeDiscountsResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.EmployeeDiscountsManage))
        {
            return GetOperationsEmployeeDiscountsResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);
        DateOnly today = Vixly.Operations.Domain.Locations.OperationsTimeZones.Today(_timeProvider.GetUtcNow(), settings?.TimeZone);
        IReadOnlyList<OperationsEmployeeDiscountLevel> levels = await _discounts.ListLevelsAsync(cancellationToken);
        IReadOnlyList<OperationsEmployeeDiscount> given = await _discounts.ListAsync(cancellationToken);
        Dictionary<Guid, Vixly.Operations.Domain.Customers.OperationsCustomer> customers = (await _customers.ListByIdsAsync(given.Select(item => item.CustomerId).ToList(), cancellationToken))
            .ToDictionary(item => item.Id);
        (IReadOnlyList<Vixly.Operations.Domain.Identity.OperationsUser> staff, int _) = await _users.ListAsync(null, 1, 500, cancellationToken);
        List<OperationsEmployeeDiscountRow> rows = new();

        foreach (OperationsEmployeeDiscount item in given)
        {
            Vixly.Operations.Domain.Identity.OperationsUser? user = staff.FirstOrDefault(person => person.Id == item.UserId) ?? await _users.GetAsync(item.UserId, cancellationToken);
            OperationsEmployeeDiscountLevel? level = levels.FirstOrDefault(entry => entry.Id == item.LevelId);
            Vixly.Operations.Domain.Customers.OperationsCustomer? customer = customers.GetValueOrDefault(item.CustomerId);
            decimal cap = level?.MonthlyCap ?? 0m;
            rows.Add(new OperationsEmployeeDiscountRow(item.UserId, user?.FullName ?? string.Empty, user?.Account.IsActive == true, customer?.Code, customer?.FullName ?? string.Empty,
                item.LevelId, level?.Name ?? string.Empty, cap - item.Left(today, cap), cap));
        }

        List<OperationsEmployeeChoice> choices = staff.Where(person => person.Account.IsActive && person.Id != access.User.Id && !person.IsOutside)
            .OrderBy(person => person.FullName, StringComparer.CurrentCulture).Select(person => new OperationsEmployeeChoice(person.Id, person.FullName)).ToList();
        return GetOperationsEmployeeDiscountsResponse.Success(settings?.EmployeeDiscounts == true, levels, rows.OrderBy(row => row.Employee, StringComparer.CurrentCulture).ToList(),
            choices, settings?.CurrencyCode ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.DefaultCurrency);
    }
}
