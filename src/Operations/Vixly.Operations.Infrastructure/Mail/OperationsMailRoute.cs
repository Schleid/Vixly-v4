namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsMailRoute.cs
//
// PURPOSE:
// Which server an Operations email may use (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the two routes
//
// IMPORTANT NOTES:
// - Vixly: staff sign-in and security, and the company's Vixly notices (plan, data export): always Vixly's server
// - Company: the company's emails to its customers and its staff's work emails: its own server when it has one
// =========================================================
public enum OperationsMailRoute
{
    Vixly = 0,
    Company = 1
}
