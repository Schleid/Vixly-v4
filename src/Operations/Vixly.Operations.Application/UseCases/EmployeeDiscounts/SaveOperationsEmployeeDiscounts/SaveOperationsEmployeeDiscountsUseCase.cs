using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.EmployeeDiscounts;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.EmployeeDiscounts;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.EmployeeDiscounts.SaveOperationsEmployeeDiscounts;

// =========================================================
// FILE: SaveOperationsEmployeeDiscountsUseCase.cs
//
// PURPOSE:
// Change employee discounts (owner, 2026-11-05, E-1 to E-3, E-7): switch them, add, change or retire a level, give or take back an employee’s.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.employee_discounts.manage company-wide only; nobody gives or changes their own; every change is in the activity history
// =========================================================
public sealed class SaveOperationsEmployeeDiscountsUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsEmployeeDiscountRepository _discounts;

    private readonly IOperationsUserRepository _users;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsEmployeeDiscountsUseCase(OperationsOwnerCheck owner, IOperationsEmployeeDiscountRepository discounts, IOperationsUserRepository users,
        IOperationsCustomerRepository customers, IOperationsSettingsRepository settings, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _discounts = discounts ?? throw new ArgumentNullException(nameof(discounts));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsEmployeeDiscountsResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsEmployeeDiscountsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return SaveOperationsEmployeeDiscountsResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.EmployeeDiscountsManage))
        {
            return SaveOperationsEmployeeDiscountsResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Guid me = access.User.Id;
        Error? refused;

        try
        {
            refused = request.Change switch
            {
                OperationsEmployeeDiscountChange.Switch => await SwitchAsync(context, request.On, me, utcNow, cancellationToken),
                OperationsEmployeeDiscountChange.SaveLevel => await LevelAsync(context, request, me, utcNow, cancellationToken),
                OperationsEmployeeDiscountChange.RetireLevel => await RetireAsync(request.LevelId, me, utcNow, cancellationToken),
                OperationsEmployeeDiscountChange.Give => await GiveAsync(context, request, me, utcNow, cancellationToken),
                OperationsEmployeeDiscountChange.TakeBack => await TakeBackAsync(request.UserId, me, cancellationToken),
                _ => OperationsEmployeeDiscountErrors.LevelInvalid
            };
        }
        catch (DomainException exception)
        {
            refused = exception.Error;
        }

        if (refused is not null)
        {
            _unitOfWork.DiscardChanges();
            return SaveOperationsEmployeeDiscountsResponse.Failure(refused);
        }

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return SaveOperationsEmployeeDiscountsResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return SaveOperationsEmployeeDiscountsResponse.Failure(OperationsEmployeeDiscountErrors.CustomerTaken);
    }

    private async Task<Error?> SwitchAsync(OperationsAuthorizationContext context, bool on, Guid me, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        Vixly.Operations.Domain.Settings.OperationsTenantSettings? found = await _settings.FindAsync(cancellationToken);
        Vixly.Operations.Domain.Settings.OperationsTenantSettings settings = found ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(context.RequiredTenantId, utcNow);

        if (found is null)
        {
            _settings.Add(settings);
        }

        bool before = settings.EmployeeDiscounts;
        settings.ChangeEmployeeDiscounts(on, utcNow);
        _audit.Record(me, "ops.employee_discounts.switched", "OperationsTenantSettings", settings.Id, before: new { on = before }, after: new { on });
        return null;
    }

    private async Task<Error?> LevelAsync(OperationsAuthorizationContext context, SaveOperationsEmployeeDiscountsRequest request, Guid me, DateTimeOffset utcNow,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<OperationsEmployeeDiscountLevel> levels = await _discounts.ListLevelsAsync(cancellationToken);

        if (request.LevelId is { } levelId)
        {
            if (levels.FirstOrDefault(level => level.Id == levelId && !level.IsRetired) is not { } level)
            {
                return OperationsEmployeeDiscountErrors.LevelNotFound;
            }

            object before = new { name = level.Name, percent = level.Percent, cap = level.MonthlyCap };
            level.Change(request.Name, request.Percent, request.MonthlyCap, utcNow);
            _audit.Record(me, "ops.employee_discounts.level_changed", nameof(OperationsEmployeeDiscountLevel), level.Id, before: before,
                after: new { name = level.Name, percent = level.Percent, cap = level.MonthlyCap });
            return null;
        }

        if (levels.Count(level => !level.IsRetired) >= OperationsEmployeeDiscountLimits.MaxLevels)
        {
            return OperationsEmployeeDiscountErrors.LevelInvalid;
        }

        OperationsEmployeeDiscountLevel added = OperationsEmployeeDiscountLevel.Create(context.RequiredTenantId, request.Name, request.Percent, request.MonthlyCap, utcNow);
        _discounts.Add(added);
        _audit.Record(me, "ops.employee_discounts.level_added", nameof(OperationsEmployeeDiscountLevel), added.Id,
            after: new { name = added.Name, percent = added.Percent, cap = added.MonthlyCap });
        return null;
    }

    private async Task<Error?> RetireAsync(Guid? levelId, Guid me, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if (levelId is not { } id || await _discounts.GetLevelAsync(id, cancellationToken) is not { IsRetired: false } level)
        {
            return OperationsEmployeeDiscountErrors.LevelNotFound;
        }

        level.Retire(utcNow);
        _audit.Record(me, "ops.employee_discounts.level_retired", nameof(OperationsEmployeeDiscountLevel), level.Id, after: new { name = level.Name });
        return null;
    }

    // E-3, E-4, E-7: an active employee other than me, their own customer account by its code, and a level in use.
    private async Task<Error?> GiveAsync(OperationsAuthorizationContext context, SaveOperationsEmployeeDiscountsRequest request, Guid me, DateTimeOffset utcNow,
        CancellationToken cancellationToken)
    {
        if (request.UserId is not { } userId || await _users.GetAsync(userId, cancellationToken) is not { Account.IsActive: true } user)
        {
            return OperationsAccessErrors.PermissionRequired;
        }

        if (userId == me)
        {
            return OperationsEmployeeDiscountErrors.OwnLevel;
        }

        if (request.LevelId is not { } levelId || await _discounts.GetLevelAsync(levelId, cancellationToken) is not { IsRetired: false } level)
        {
            return OperationsEmployeeDiscountErrors.LevelNotFound;
        }

        string code = (request.CustomerCode ?? string.Empty).Trim().ToUpperInvariant();

        if (code.Length is 0 or > 40 || await _customers.FindByCodeAsync(code, cancellationToken) is not { Status: Vixly.Operations.Domain.Customers.OperationsCustomerStatus.Active } customer)
        {
            return OperationsEmployeeDiscountErrors.CustomerNotFound;
        }

        if (await _discounts.FindByCustomerAsync(customer.Id, cancellationToken) is { } other && other.UserId != userId)
        {
            return OperationsEmployeeDiscountErrors.CustomerTaken;
        }

        OperationsEmployeeDiscount? current = await _discounts.FindByUserAsync(userId, cancellationToken);
        object? before = current is null ? null : new { customer = current.CustomerId, level = current.LevelId };

        if (current is null)
        {
            current = OperationsEmployeeDiscount.Give(context.RequiredTenantId, userId, customer.Id, level.Id, me, utcNow);
            _discounts.Add(current);
        }
        else
        {
            current.Change(customer.Id, level.Id, me, utcNow);
        }

        _audit.Record(me, "ops.employee_discounts.given", nameof(OperationsEmployeeDiscount), current.Id, before: before,
            after: new { employee = user.FullName, customer = customer.Code, level = level.Name, percent = level.Percent, cap = level.MonthlyCap });
        return null;
    }

    private async Task<Error?> TakeBackAsync(Guid? userId, Guid me, CancellationToken cancellationToken)
    {
        if (userId is not { } id || await _discounts.FindByUserAsync(id, cancellationToken) is not { } current)
        {
            return OperationsEmployeeDiscountErrors.LevelNotFound;
        }

        if (id == me)
        {
            return OperationsEmployeeDiscountErrors.OwnLevel;
        }

        _discounts.Remove(current);
        _audit.Record(me, "ops.employee_discounts.taken_back", nameof(OperationsEmployeeDiscount), current.Id, before: new { customer = current.CustomerId, level = current.LevelId });
        return null;
    }
}
