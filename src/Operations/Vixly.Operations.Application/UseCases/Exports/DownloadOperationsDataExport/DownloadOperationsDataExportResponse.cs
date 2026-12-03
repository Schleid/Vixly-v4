using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExport;

// =========================================================
// FILE: DownloadOperationsDataExportResponse.cs
//
// PURPOSE:
// The Owner downloads the company's data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class DownloadOperationsDataExportResponse
{
    private DownloadOperationsDataExportResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public DateTimeOffset ReadyUtc { get; private init; }

    public static DownloadOperationsDataExportResponse Success(byte[] content, DateTimeOffset readyUtc) => new() { Succeeded = true, Content = content, ReadyUtc = readyUtc };

    public static DownloadOperationsDataExportResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new DownloadOperationsDataExportResponse { Error = error };
    }
}
