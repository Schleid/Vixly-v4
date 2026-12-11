using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsLegalSettings;

// =========================================================
// FILE: GetOperationsLegalSettingsResponse.cs
//
// PURPOSE:
// The result of: reads the company's legal settings: privacy notice before sign-up and the answer period (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsLegalSettingsResponse
{
    private GetOperationsLegalSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public bool PrivacyBeforeSignUp { get; private init; }

    public int DataRequestDays { get; private init; }

    public bool PrivacyPublished { get; private init; }

    public bool CanEdit { get; private init; }

    public static GetOperationsLegalSettingsResponse Success(bool privacyBeforeSignUp, int dataRequestDays, bool privacyPublished, bool canEdit)
    {
        return new GetOperationsLegalSettingsResponse { Succeeded = true, PrivacyBeforeSignUp = privacyBeforeSignUp, DataRequestDays = dataRequestDays, PrivacyPublished = privacyPublished, CanEdit = canEdit };
    }

    public static GetOperationsLegalSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsLegalSettingsResponse { Error = error };
    }
}
