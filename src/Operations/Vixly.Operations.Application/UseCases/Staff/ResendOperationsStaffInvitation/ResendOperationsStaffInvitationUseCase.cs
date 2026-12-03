using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Staff;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Branding;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Identity;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Application.UseCases.Staff.ResendOperationsStaffInvitation;

// =========================================================
// FILE: ResendOperationsStaffInvitationUseCase.cs
//
// PURPOSE:
// Sends a staff member's invitation again, to a corrected address when it was mistyped (owner, 2026-11-05: "the email never
// reaches"; "give user a way to fix the email in case there was an error").
//
// RESPONSIBILITIES:
// - Only while the person has not set up the account (also once the 72 hours are over)
// - The same rules as inviting them: the right to invite and give roles, everything their roles give, a fresh code
// - Correct the address first when a new one is typed: never another staff member's, never a customer's
// - Send a fresh link (every earlier one stops working), at most 5 times an hour, and record who sent it and to where
//
// IMPORTANT NOTES:
// - One use case per behaviour (Global Standard 5.1)
// - Never the Owner (Control invites the Owner) or oneself; only the Owner sends to an Administrator
// - The correction and the new link are saved before the email leaves: when the mail server refuses it, sending again is safe
// =========================================================
public sealed class ResendOperationsStaffInvitationUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsUserRepository _users;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsRoleRepository _roles;

    private readonly IOperationsLocationRepository _locations;

    private readonly IOperationsAccountTokenRepository _tokens;

    private readonly IOperationsSecretGenerator _secrets;

    private readonly IOperationsBrandRepository _brands;

    private readonly IOperationsIdentityMailer _mailer;

    private readonly IOperationsPortalLinks _links;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ResendOperationsStaffInvitationUseCase(
        OperationsAccess access,
        IOperationsUserRepository users,
        IOperationsCustomerRepository customers,
        IOperationsRoleRepository roles,
        IOperationsLocationRepository locations,
        IOperationsAccountTokenRepository tokens,
        IOperationsSecretGenerator secrets,
        IOperationsBrandRepository brands,
        IOperationsIdentityMailer mailer,
        IOperationsPortalLinks links,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _roles = roles ?? throw new ArgumentNullException(nameof(roles));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _mailer = mailer ?? throw new ArgumentNullException(nameof(mailer));
        _links = links ?? throw new ArgumentNullException(nameof(links));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ResendOperationsStaffInvitationResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        ResendOperationsStaffInvitationRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.StaffInvite, true, cancellationToken);

        if (refused is not null)
        {
            return ResendOperationsStaffInvitationResponse.Failure(refused);
        }

        if (await _users.GetAsync(request.UserId, cancellationToken) is not { } user)
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsCommonErrors.NotFound);
        }

        if (user.Id == access!.User.Id)
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsRoleErrors.NotYourself);
        }

        if (user.IsOwner)
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsRoleErrors.OwnerProtected);
        }

        if (user.IsAdministrator && !access.IsOwner)
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsAccessErrors.OwnerOnly);
        }

        if (user.Account.Status != OperationsUserAccountStatus.Invited)
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsStaffErrors.NotInvited);
        }

        // Sending the link again gives the person's roles to whoever reads that inbox: only someone who could invite them now may.
        if (!await CouldInviteAsync(context, access, user, cancellationToken))
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (await _tokens.CountSinceAsync(user.Id, OperationsAccountTokenPurpose.Invitation, utcNow.AddHours(-1), cancellationToken)
            >= OperationsIdentityLimits.InvitationResendsPerHour)
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsStaffErrors.InvitationResendLimit);
        }

        string before = user.Email.Value;

        if (!string.IsNullOrWhiteSpace(request.Email) && !string.Equals(request.Email.Trim(), before, StringComparison.OrdinalIgnoreCase))
        {
            if (!EmailAddress.TryCreate(request.Email, out EmailAddress? corrected))
            {
                return ResendOperationsStaffInvitationResponse.Failure(OperationsStaffErrors.EmailInvalid);
            }

            if (await _users.FindByEmailAsync(corrected!, cancellationToken) is { } other && other.Id != user.Id)
            {
                return ResendOperationsStaffInvitationResponse.Failure(OperationsStaffErrors.EmailTaken);
            }

            // Review item 3: a customer's email never becomes a work account (accepting the invitation would refuse it anyway).
            if (await _customers.IsCustomerEmailAnywhereAsync(corrected!, cancellationToken))
            {
                return ResendOperationsStaffInvitationResponse.Failure(OperationsStaffErrors.EmailUnavailable);
            }

            try
            {
                user.CorrectInvitedEmail(corrected!, utcNow);
            }
            catch (DomainException exception)
            {
                return ResendOperationsStaffInvitationResponse.Failure(exception.Error);
            }
        }

        foreach (OperationsAccountToken earlier in await _tokens.ListUnusedAsync(user.Id, OperationsAccountTokenPurpose.Invitation, cancellationToken))
        {
            earlier.Revoke(utcNow);
        }

        OperationsSecret secret = _secrets.NewToken();
        _tokens.Add(OperationsAccountToken.Issue(context.RequiredTenantId, user.Id, OperationsAccountTokenPurpose.Invitation, secret.Hash, utcNow));
        _audit.Record(access.User.Id, "ops.staff.invitation_resent", nameof(OperationsUser), user.Id, before: new { email = before }, after: new { email = user.Email.Value });

        if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return ResendOperationsStaffInvitationResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
        }

        OperationsTenantBrand? brand = await _brands.FindAsync(cancellationToken);

        try
        {
            await _mailer.SendOwnerInvitationAsync(
                new OperationsOwnerInvitationMail(user.Email.Value, user.FullName, user.PreferredLanguage, brand?.DisplayName ?? string.Empty,
                    _links.Page(request.PortalSlug, "/invitation?token=" + Uri.EscapeDataString(secret.Value)), (int)OperationsIdentityLimits.InvitationLifetime.TotalHours),
                cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _audit.Record(access.User.Id, "ops.staff.invitation_mail_failed", nameof(OperationsUser), user.Id, arguments: new { error = exception.GetType().Name });
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
            return ResendOperationsStaffInvitationResponse.Failure(OperationsStaffErrors.InvitationMailFailed);
        }

        return ResendOperationsStaffInvitationResponse.Success();
    }

    // The rules of InviteOperationsStaffMember, for the roles the person holds now (a partner agent: the partner's warehouse).
    private async Task<bool> CouldInviteAsync(OperationsAuthorizationContext context, OperationsAccessView access, OperationsUser user, CancellationToken cancellationToken)
    {
        if (!access.HasTenantWide(OperationsPermissions.RolesGrant))
        {
            return false;
        }

        if (user.PartnerWarehouseId is { } partnerWarehouseId)
        {
            if (await _locations.GetWarehouseAsync(partnerWarehouseId, cancellationToken) is not { OperatedBy: OperationsDestinationOperator.Partner, Status: OperationsLocationStatus.Active } warehouse)
            {
                return false;
            }

            IEnumerable<string> gives = warehouse.PartnerHandlesMoney ? OperationsPermissions.PartnerAgent.Concat(OperationsPermissions.PartnerMoney) : OperationsPermissions.PartnerAgent;
            return gives.All(permission => access.CoversWarehouse(permission, warehouse.Id, warehouse.BranchId))
                && (await _access.PartnerScopeAsync(context, partnerWarehouseId, cancellationToken)).Open;
        }

        foreach (OperationsRoleGrant grant in (await _roles.ListGrantsAsync(user.Id, cancellationToken)).Where(grant => grant.IsActive))
        {
            OperationsRole? role = await _roles.GetAsync(grant.RoleId, cancellationToken);
            Guid? branchOfWarehouse = grant.Scope == OperationsRoleScope.Warehouse && grant.ScopeId is { } warehouseId
                ? (await _locations.GetWarehouseAsync(warehouseId, cancellationToken))?.BranchId
                : null;

            if (role is null || !access.CanGrant(role, grant.Scope, grant.ScopeId, branchOfWarehouse))
            {
                return false;
            }
        }

        return true;
    }
}
