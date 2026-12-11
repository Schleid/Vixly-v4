using System.Text.RegularExpressions;

namespace Vixly.Operations.Infrastructure.Exports;

// =========================================================
// FILE: OperationsDataExportRules.cs
//
// PURPOSE:
// What the company data export leaves out (owner, 2026-11-26): data only, never a secret.
//
// RESPONSIBILITIES:
// - List the tables never exported, and the columns left out or known to be safe
// - Say whether a column may be exported
//
// IMPORTANT NOTES:
// - A test fails when a column whose name looks secret is on neither list, so a new one cannot be exported by accident
// - Files (stored keys and binary columns) are left out: data only (owner, 2026-11-26)
// =========================================================
public static partial class OperationsDataExportRules
{
    // Sessions, sign-in secrets, queues and the system's own tables: nothing of the company's records.
    public static IReadOnlySet<string> SkippedTables { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "DataProtectionKeys", "JobRuns", "PlatformFeedPositions", "OutboxMessages", "DataExports", "DataDeletions",
        "CustomerSessions", "CustomerTokens", "AccountTokens", "SignInChallenges", "UserSessions", "UserRecoveryCodes", "UserAuthenticatorApps",
        "StaffPins", "PrintPairings",

        // Driver and customer apps (2026-12-10): map places worked out from the addresses (already exported), by a hashed key; the map service's terms limit keeping them.
        "AddressPoints",

        // Driver app (2026-12-10): phones' push tokens, technical and replaced by the phone on its own.
        "PushTokens"
    };

    // Secrets and the file store's internal keys.
    public static IReadOnlySet<string> LeftOutColumns { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "ApiKeys.SecretHash", "CardProviders.SecretKeyProtected", "CardProviders.WebhookSecretProtected", "CompanyMails.PasswordProtected", "Customers.PasswordHash", "UserAccounts.PasswordHash",
        "TextProviders.AuthTokenProtected", "WebhookEndpoints.SecretProtected", "WebhookDeliveries.LeaseToken", "CustomerScreens.SecretHash", "CustomerScreens.PairingCodeHash",
        "DeliveryStops.TrackTokenHash", "DeliveryStops.NearTokenHash", "PrintAgents.KeyHash", "StaffBadges.CodeHash", "Shipments.PickupCodeProtected", "ScreenRecords.TermsHash",
        "CreditContracts.FileKeyEn", "CreditContracts.FileKeyFr", "CreditContracts.FileKeyEs", "CreditSignatures.SignedFileKey", "CustomerTermsAcceptances.EvidenceKey",
        "DeliveryStops.SignatureKey", "DeliveryStops.PhotoKey", "HoldAnswers.DocumentKey", "ParcelPhotos.StorageKey", "PickupReleases.SignatureKey", "PickupReleases.PhotoKey",
        "Shipments.CustomerSignatureKey", "Shipments.DestinationBillKey", "TenantSettings.ZelleQrKey", "Tickets.ProofKey"
    };

    // Names that look secret but are not: hints, public keys, report and template names, and the keys that stop a form being sent twice.
    public static IReadOnlySet<string> SafeColumns { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "ApiKeys.KeyId", "CardProviders.PublishableKey", "CardProviders.KeyHint", "TextProviders.TokenHint", "WebhookEndpoints.SecretHint",
        "ReportSchedules.ReportKey", "Roles.TemplateKey", "SiteTexts.Key", "TrackingEvents.IdempotencyKey", "AccountPayments.RequestKey", "Bundles.RequestKey",
        "Claims.LastCommandKey", "CollectionRequests.RequestKey", "CreditNotes.RequestKey", "DeliveryRoutes.RequestKey", "Dispatches.RequestKey", "InboundDeliveries.OpenKey", "Refunds.RequestKey",
        "Parcels.OriginKey", "Payments.RequestKey", "PickupReleases.RequestKey", "Quotes.RequestKey", "RepackBoxes.RequestKey", "Shipments.RequestKey", "SupplySales.LastKey",
        "Tickets.LastCommandKey"
    };

    public static bool LooksSecret(string column) => SecretName().IsMatch(column ?? string.Empty);

    public static bool Exported(string table, string column, bool binary) =>
        !binary && !LeftOutColumns.Contains(table + "." + column) && (!LooksSecret(column) || SafeColumns.Contains(table + "." + column));

    [GeneratedRegex("(Hash|Secret|Token|Key|Salt|Password|Pin|Cipher|Encrypted|Protected|Otp|Nonce)", RegexOptions.CultureInvariant)]
    private static partial Regex SecretName();
}
