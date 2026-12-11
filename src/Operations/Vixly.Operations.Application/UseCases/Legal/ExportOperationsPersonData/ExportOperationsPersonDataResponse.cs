using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.ExportOperationsPersonData;

// =========================================================
// FILE: ExportOperationsPersonDataResponse.cs
//
// PURPOSE:
// The result of: gives one customer's data as a ZIP of CSV files, for a data request (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ExportOperationsPersonDataResponse
{
    private ExportOperationsPersonDataResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public string FileName { get; private init; } = string.Empty;

    public static ExportOperationsPersonDataResponse Success(byte[] content, string fileName)
    {
        return new ExportOperationsPersonDataResponse { Succeeded = true, Content = content, FileName = fileName };
    }

    public static ExportOperationsPersonDataResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ExportOperationsPersonDataResponse { Error = error };
    }
}
