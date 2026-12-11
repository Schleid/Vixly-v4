using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.RecordPlatformProviderObjection;

// =========================================================
// FILE: RecordPlatformProviderObjectionResponse.cs
//
// PURPOSE:
// The result of: records a company's objection to a service provider (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class RecordPlatformProviderObjectionResponse
{
    private RecordPlatformProviderObjectionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static RecordPlatformProviderObjectionResponse Success()
    {
        return new RecordPlatformProviderObjectionResponse { Succeeded = true };
    }

    public static RecordPlatformProviderObjectionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new RecordPlatformProviderObjectionResponse { Error = error };
    }
}
