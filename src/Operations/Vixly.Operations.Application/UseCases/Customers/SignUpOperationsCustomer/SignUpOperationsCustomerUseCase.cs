using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Identity;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Application.UseCases.Customers.SignUpOperationsCustomer;

// =========================================================
// FILE: SignUpOperationsCustomerUseCase.cs
//
// PURPOSE:
// A customer signs up on the tenant portal (Slice 2).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - One use case per behaviour (Global Standard 5.1)
// =========================================================
public sealed class SignUpOperationsCustomerUseCase
{
    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsUserRepository _staff;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsPasswordHasher _hasher;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsRequestMetadata _metadata;

    private readonly IOperationsSettingsRepository _settings;

    public SignUpOperationsCustomerUseCase(
        IOperationsCustomerRepository customers,
        IOperationsUserRepository staff,
        OperationsCustomerAccounts accounts,
        IOperationsPasswordHasher hasher,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        IOperationsCustomerTermsRepository terms,
        IOperationsRequestMetadata metadata,
        IOperationsSettingsRepository settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _staff = staff ?? throw new ArgumentNullException(nameof(staff));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<SignUpOperationsCustomerResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        SignUpOperationsCustomerRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (!EmailAddress.TryCreate(request.Email, out EmailAddress? email))
        {
            return SignUpOperationsCustomerResponse.Failure(OperationsCustomerAuthErrors.EmailInvalid);
        }

        if (!LanguageCode.TryCreate(request.Language, out LanguageCode? language) || language!.Value is not ("en" or "fr" or "es"))
        {
            return SignUpOperationsCustomerResponse.Failure(OperationsCustomerAuthErrors.LanguageInvalid);
        }

        if (OperationsPasswordPolicy.Check(request.Password, email!.Value) is { } weak)
        {
            return SignUpOperationsCustomerResponse.Failure(weak);
        }

        // Every field is checked before the look-up, so a known email cannot be told from its answer (review M1).
        try
        {
            OperationsCustomer.CheckDetails(request.FirstName, request.LastName, request.CompanyName, request.Phone);
        }
        catch (DomainException exception)
        {
            return SignUpOperationsCustomerResponse.Failure(exception.Error);
        }

        // Owner, 2026-11-25: when the company asks its customers to accept its terms, the box is ticked for the version in effect.
        Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsDocument? terms =
            await _terms.CurrentAsync(Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Terms, _accounts.UtcNow, cancellationToken);

        if (terms is { NeedsAcceptance: true } && !string.Equals(terms.Version, request.TermsVersion?.Trim(), StringComparison.Ordinal))
        {
            return SignUpOperationsCustomerResponse.Failure(Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsErrors.AcceptAtSignUp);
        }

        // Owner, 2026-12-03 (company policy, industry standard): no sign-up while the company asks for a privacy notice first and none is published.
        if ((await _settings.FindAsync(cancellationToken))?.PrivacyBeforeSignUp == true
            && await _terms.CurrentAsync(Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Privacy, _accounts.UtcNow, cancellationToken) is null)
        {
            return SignUpOperationsCustomerResponse.Failure(Vixly.Operations.Domain.Legal.OperationsPrivacyErrors.SignUpClosed);
        }

        // Hashed first, so a known email takes as long as a new one.
        string passwordHash = _hasher.Hash(request.Password);

        // The same answer whether or not the email is known: an existing customer gets an email instead (no enumeration).
        if (await _customers.FindByEmailAsync(email, cancellationToken) is { } existing)
        {
            if (existing.Status == OperationsCustomerStatus.PendingVerification)
            {
                await _accounts.SendLinkAsync(existing, OperationsCustomerTokenPurpose.Verification, request.PortalSlug, cancellationToken);
            }
            else if (existing.Status is not (OperationsCustomerStatus.Closed or OperationsCustomerStatus.Banned))
            {
                await _accounts.SendAsync(existing, OperationsCustomerMailKind.AccountExists, _accounts.SignInLink(request.PortalSlug), cancellationToken);
            }

            return SignUpOperationsCustomerResponse.Success();
        }

        // Review item 3: a work email (at any company) never opens a customer account. The same answer on screen; the email says why.
        if (await _staff.IsStaffEmailAnywhereAsync(email, cancellationToken))
        {
            await _accounts.SendNotAllowedAsync(email, request.FirstName, language, request.PortalSlug, cancellationToken);
            return SignUpOperationsCustomerResponse.Success();
        }

        // Owner, 2026-10-31: a banned customer's phone never opens another account; the same answer on screen, no email.
        if (await new OperationsBannedContacts(_customers).IsBannedAsync(null, request.Phone, cancellationToken))
        {
            return SignUpOperationsCustomerResponse.Success();
        }

        OperationsCustomer customer;

        try
        {
            customer = OperationsCustomer.SignUp(context.RequiredTenantId, request.FirstName, request.LastName, request.CompanyName, email, request.Phone, language, passwordHash, _accounts.UtcNow);
        }
        catch (DomainException exception)
        {
            return SignUpOperationsCustomerResponse.Failure(exception.Error);
        }

        _customers.Add(customer);
        _audit.Record(null, "ops.customers.signed_up", nameof(OperationsCustomer), customer.Id);

        if (terms is { NeedsAcceptance: true })
        {
            _terms.Add(Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsAcceptance.Online(context.RequiredTenantId, customer.Id, terms, language!.Value, true,
                _metadata.ClientIp, _metadata.UserAgent, _accounts.UtcNow));
        }

        return await _accounts.SendLinkAsync(customer, OperationsCustomerTokenPurpose.Verification, request.PortalSlug, cancellationToken)
            ? SignUpOperationsCustomerResponse.Success()
            : SignUpOperationsCustomerResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
