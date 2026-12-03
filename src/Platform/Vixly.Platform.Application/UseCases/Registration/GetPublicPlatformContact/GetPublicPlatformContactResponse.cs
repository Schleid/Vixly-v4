using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Registration.GetPublicPlatformContact;

// =========================================================
// FILE: GetPublicPlatformContactResponse.cs
//
// PURPOSE:
// Vixly's own support phone and email for the public site's Contact page (owner, 2026-11-10).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1); both values are empty until the company profile is filled in
// =========================================================
public sealed class GetPublicPlatformContactResponse
{
    private GetPublicPlatformContactResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public string? Phone { get; private init; }

    public string? Email { get; private init; }

    public static GetPublicPlatformContactResponse Success(string? phone, string? email)
    {
        return new GetPublicPlatformContactResponse { Succeeded = true, Phone = phone, Email = email };
    }

    public static GetPublicPlatformContactResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPublicPlatformContactResponse { Error = error };
    }
}
