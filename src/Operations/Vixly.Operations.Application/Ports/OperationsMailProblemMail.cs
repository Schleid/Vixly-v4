using Vixly.Shared.Kernel.Localization;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsMailProblemMail.cs
//
// PURPOSE:
// The email to an administrator that the company's mail server is not working (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the recipient, the reason, since when, how many emails wait and the settings link
//
// IMPORTANT NOTES:
// - Always sent through Vixly's server, never the company's
// =========================================================
public sealed record OperationsMailProblemMail(string ToAddress, string ToName, LanguageCode Language, string CompanyName, string Reason, DateTimeOffset SinceUtc, int Held,
    string Link);
