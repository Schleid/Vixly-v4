namespace Vixly.Operations.Application.UseCases.Credit.UploadOperationsCreditContract;

// =========================================================
// FILE: UploadOperationsCreditContractRequest.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): upload a new version, a PDF per language.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class UploadOperationsCreditContractRequest
{
    public byte[]? FileEn { get; init; }

    public byte[]? FileFr { get; init; }

    public byte[]? FileEs { get; init; }

    // Ask every customer with an account to sign (current customers, or everyone again for a new version).
    public bool AskEveryone { get; init; }

    public string PortalSlug { get; init; } = string.Empty;
}
