namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsPdfTools.cs
//
// PURPOSE:
// Checks and joins PDF files (credit accounts, owner, 2026-11-11, section 8): the company's contract and the signed copy.
//
// RESPONSIBILITIES:
// - Tell whether a file is a PDF that can be read
// - Join several PDFs into one, in order
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; the contents are never shown to anyone else
// =========================================================
public interface IOperationsPdfTools
{
    bool IsReadable(byte[] pdf);

    byte[] Merge(IReadOnlyList<byte[]> pdfs);
}
