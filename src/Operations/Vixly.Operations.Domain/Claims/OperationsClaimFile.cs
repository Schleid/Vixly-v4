namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimFile.cs
//
// PURPOSE:
// One piece of evidence added to a claim: a photo, the purchase invoice, the receipt signed at delivery (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - Where the file is kept, its type and fingerprint, its name, who added it and when
//
// IMPORTANT NOTES:
// - The file itself is in the company file store, checked by its first bytes (PDF, PNG or JPEG)
// =========================================================
public sealed class OperationsClaimFile
{
    private OperationsClaimFile()
    {
        Key = string.Empty;
        ContentType = string.Empty;
        Sha256 = string.Empty;
        Name = string.Empty;
    }

    internal OperationsClaimFile(Guid id, string key, string contentType, string sha256, string name, int bytes, bool fromCustomer, Guid? userId, DateTimeOffset utc)
    {
        (Id, Key, ContentType, Sha256, Name, Bytes, FromCustomer, UserId, Utc) = (id, key, contentType, sha256, name, bytes, fromCustomer, userId, utc);
    }

    public Guid Id { get; private set; }

    public string Key { get; private set; }

    public string ContentType { get; private set; }

    public string Sha256 { get; private set; }

    public string Name { get; private set; }

    public int Bytes { get; private set; }

    public bool FromCustomer { get; private set; }

    public Guid? UserId { get; private set; }

    public DateTimeOffset Utc { get; private set; }
}
