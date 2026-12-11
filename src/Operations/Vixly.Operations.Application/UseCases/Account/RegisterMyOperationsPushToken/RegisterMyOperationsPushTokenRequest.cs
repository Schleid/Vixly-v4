namespace Vixly.Operations.Application.UseCases.Account.RegisterMyOperationsPushToken;

// =========================================================
// FILE: RegisterMyOperationsPushTokenRequest.cs
//
// PURPOSE:
// The driver app gives its push token for the person signed in (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Platform: android or ios
// =========================================================
public sealed class RegisterMyOperationsPushTokenRequest
{
    public string? Token { get; init; }

    public string? Platform { get; init; }
}
