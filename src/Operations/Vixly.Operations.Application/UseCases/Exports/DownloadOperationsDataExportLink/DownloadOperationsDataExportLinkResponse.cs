using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExportLink;

// =========================================================
// FILE: DownloadOperationsDataExportLinkResponse.cs
//
// PURPOSE:
// The file behind the emailed link, or why there is none (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the ZIP and its date
//
// IMPORTANT NOTES:
// - One answer for unknown, expired and wrong links
// =========================================================
public sealed class DownloadOperationsDataExportLinkResponse
{
    private DownloadOperationsDataExportLinkResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public DateTimeOffset ReadyUtc { get; private init; }

    public static DownloadOperationsDataExportLinkResponse Success(byte[] content, DateTimeOffset readyUtc) => new() { Succeeded = true, Content = content, ReadyUtc = readyUtc };

    public static DownloadOperationsDataExportLinkResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new DownloadOperationsDataExportLinkResponse { Error = error };
    }
}
