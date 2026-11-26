using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsCreditContract.cs
//
// PURPOSE:
// One version of the company's credit contract (credit accounts, owner, 2026-11-11, section 8): a PDF per language.
//
// RESPONSIBILITIES:
// - Hold the version number, who uploaded it and the stored file of each language
// - Choose the file for a customer's language, else the first one there is
//
// IMPORTANT NOTES:
// - Never changed once uploaded: a new upload is a new version; a signed contract keeps its version
// - At least one language
// =========================================================
public sealed class OperationsCreditContract : OperationsEntity
{
    public const int MaxBytes = 10 * 1024 * 1024;

    private OperationsCreditContract()
    {
    }

    private OperationsCreditContract(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
    }

    public int Version { get; private set; }

    public Guid UploadedByUserId { get; private set; }

    public string? FileKeyEn { get; private set; }

    public string? FileKeyFr { get; private set; }

    public string? FileKeyEs { get; private set; }

    // Every customer was asked to sign this version again.
    public bool AskedEveryone { get; private set; }

    public static OperationsCreditContract Upload(Guid tenantId, int version, string? fileKeyEn, string? fileKeyFr, string? fileKeyEs, bool askedEveryone, Guid userId,
        DateTimeOffset utcNow)
    {
        if (version < 1 || (fileKeyEn is null && fileKeyFr is null && fileKeyEs is null))
        {
            throw new DomainException(OperationsCreditErrors.ContractFileInvalid);
        }

        return new OperationsCreditContract(tenantId, utcNow)
        {
            Version = version, FileKeyEn = fileKeyEn, FileKeyFr = fileKeyFr, FileKeyEs = fileKeyEs, AskedEveryone = askedEveryone, UploadedByUserId = userId
        };
    }

    // The customer's language, else English, French, Spanish: the first there is.
    public (string Language, string FileKey) FileFor(string? language) => language switch
    {
        "fr" when FileKeyFr is not null => ("fr", FileKeyFr),
        "es" when FileKeyEs is not null => ("es", FileKeyEs),
        "en" when FileKeyEn is not null => ("en", FileKeyEn),
        _ => FileKeyEn is not null ? ("en", FileKeyEn) : FileKeyFr is not null ? ("fr", FileKeyFr) : ("es", FileKeyEs!)
    };

    public IReadOnlyList<string> Languages =>
        new[] { ("en", FileKeyEn), ("fr", FileKeyFr), ("es", FileKeyEs) }.Where(item => item.Item2 is not null).Select(item => item.Item1).ToList();

    // A real PDF: starts with %PDF- and ends with %%EOF (a parse check is made when the signed copy is built).
    public static bool LooksLikePdf(byte[]? content)
    {
        if (content is not { Length: > 64 and <= MaxBytes } || content[0] != 0x25 || content[1] != 0x50 || content[2] != 0x44 || content[3] != 0x46 || content[4] != 0x2D)
        {
            return false;
        }

        string tail = System.Text.Encoding.ASCII.GetString(content, Math.Max(0, content.Length - 1024), Math.Min(1024, content.Length));
        return tail.Contains("%%EOF", StringComparison.Ordinal);
    }
}
