namespace Vixly.Operations.Infrastructure.Push;

// =========================================================
// FILE: OperationsPushOptions.cs
//
// PURPOSE:
// The push notification service for the driver app (driver and customer apps design 2026-12-10, section 13.4), section "OperationsPush".
//
// RESPONSIBILITIES:
// - The Firebase service account (its JSON key file's text) and the two Google addresses
//
// IMPORTANT NOTES:
// - FirebaseServiceAccount is a secret: environment variable OperationsPush__FirebaseServiceAccount only, never web.config
// - Empty: no push notifications; everything else works
// =========================================================
public sealed class OperationsPushOptions
{
    public const string SectionName = "OperationsPush";

    public string FirebaseServiceAccount { get; set; } = string.Empty;

    public string TokenUrl { get; set; } = "https://oauth2.googleapis.com/token";

    public string SendUrl { get; set; } = "https://fcm.googleapis.com/v1/projects/{project}/messages:send";
}
