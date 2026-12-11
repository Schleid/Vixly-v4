namespace Vixly.Platform.Application.UseCases.Compliance;

// =========================================================
// FILE: PlatformComplianceMail.cs
//
// PURPOSE:
// What one compliance email says (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the email kind and carry its values; Texts are text keys to put in the reader's language
//
// IMPORTANT NOTES:
// - Kinds: provider_change, incident_notice, data_request_forwarded
// =========================================================
public sealed record PlatformComplianceMail(string Kind, IReadOnlyDictionary<string, string> Values, IReadOnlyDictionary<string, string> Texts);
