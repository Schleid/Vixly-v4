namespace Vixly.Operations.Application.UseCases.Mail.SaveOperationsCompanyMail;

// =========================================================
// FILE: SaveOperationsCompanyMailRequest.cs
//
// PURPOSE:
// Saves the company's own mail server; its emails keep using Vixly's server until a test passes (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsCompanyMailRequest
{
    public string? FromAddress { get; init; }

    public string? FromName { get; init; }

    public string? ReplyTo { get; init; }

    public string? Host { get; init; }

    public int Port { get; init; }

    public bool UseTls { get; init; }

    public string? UserName { get; init; }

    // Empty keeps the password already saved.
    public string? Password { get; init; }
}
