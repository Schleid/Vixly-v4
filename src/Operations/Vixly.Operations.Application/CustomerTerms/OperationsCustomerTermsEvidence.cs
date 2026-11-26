namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsEvidence.cs
//
// PURPOSE:
// What a signature or a scanned paper may be (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Tell a PDF, PNG or JPEG by its first bytes
// - Name the size limits
//
// IMPORTANT NOTES:
// - Nothing else is kept: a file that is not one of the three is refused
// =========================================================
public static class OperationsCustomerTermsEvidence
{
    public const int SignatureMaxBytes = 200_000;

    public const int ScanMaxBytes = 5 * 1024 * 1024;

    public static string? TypeOf(byte[]? content) => content switch
    {
        { Length: > 60 } when content.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }) => "image/png",
        { Length: > 60 } when content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF => "image/jpeg",
        { Length: > 60 } when content.AsSpan(0, 5).SequenceEqual("%PDF-"u8) => "application/pdf",
        _ => null
    };
}
