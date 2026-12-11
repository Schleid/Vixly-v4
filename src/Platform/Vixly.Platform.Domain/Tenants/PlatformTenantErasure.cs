using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Platform.Domain.Tenants;

// =========================================================
// FILE: PlatformTenantErasure.cs
//
// PURPOSE:
// What replaces a company's personal details once its data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - An emptied contact and company details that keep the names and the country
//
// IMPORTANT NOTES:
// - Email and phone cannot be empty in the model, so they take values that reach no one: the reserved domain
//   "invalid" (RFC 2606) and a phone number of zeros. The pages show "Data deleted" instead of them
// =========================================================
public static class PlatformTenantErasure
{
    public const string Removed = "-";

    public static EmailAddress Email { get; } = EmailAddress.Create("removed@removed.invalid");

    public static PhoneNumber Phone { get; } = PhoneNumber.Create("0000000");

    public static PlatformTenantContactDetails Contact() =>
        PlatformTenantContactDetails.Create(PlatformTenantContactRole.Owner, Removed, Email, null);

    public static PlatformPostalAddress Address(string countryCode) =>
        PlatformPostalAddress.Create(Removed, null, Removed, null, null, countryCode);

    public static PlatformCompanyDetails Company(PlatformCompanyDetails company)
    {
        ArgumentNullException.ThrowIfNull(company);
        return PlatformCompanyDetails.Create(company.LegalName, company.TradingName, Email, Phone, Address(company.Address.CountryCode));
    }
}
