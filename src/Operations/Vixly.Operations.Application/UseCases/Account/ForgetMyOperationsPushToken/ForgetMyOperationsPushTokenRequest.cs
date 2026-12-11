namespace Vixly.Operations.Application.UseCases.Account.ForgetMyOperationsPushToken;

// =========================================================
// FILE: ForgetMyOperationsPushTokenRequest.cs
//
// PURPOSE:
// The driver app forgets its push token at sign-out or when it leaves the company (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - The token the app holds
// =========================================================
public sealed class ForgetMyOperationsPushTokenRequest
{
    public string? Token { get; init; }
}
