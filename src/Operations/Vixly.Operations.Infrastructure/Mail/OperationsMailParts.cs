namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsMailParts.cs
//
// PURPOSE:
// One email as written, before it is designed and sent: what a held email keeps (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the recipient, the sender name, the language, the texts, the footer, the reply address and the file
//
// IMPORTANT NOTES:
// - See the design: legal tools and the company's own email (2026-12-03)
// =========================================================
public sealed record OperationsMailParts(string Kind, string ToAddress, string ToName, string FromName, string Language, string Subject, string Body, string? Button,
    IReadOnlyList<string> Footer, string? ReplyTo, (string Name, string ContentType, byte[] Content)? Attachment);
