using Vixly.Shared.Kernel.Localization;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsDataExportMail.cs
//
// PURPOSE:
// An email about the company data export (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry what the email says
//
// IMPORTANT NOTES:
// - Kind: started, ready, failed or link (the account ended; the link works without signing in)
// =========================================================
public sealed record OperationsDataExportMail(string Kind, string ToAddress, string ToName, LanguageCode Language, string CompanyName, string Link, string Expires);
