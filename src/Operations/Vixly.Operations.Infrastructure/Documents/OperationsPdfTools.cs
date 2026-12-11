using QuestPDF.Fluent;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Infrastructure.Documents;

// =========================================================
// FILE: OperationsPdfTools.cs
//
// PURPOSE:
// Checks and joins PDF files with QuestPDF's document operations (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - A file is readable when it can be opened and written again
// - Join PDFs in order into one
//
// IMPORTANT NOTES:
// - Works on private temporary files, always deleted
// - An encrypted or broken PDF is not readable
// =========================================================
internal sealed class OperationsPdfTools : IOperationsPdfTools
{
    public bool IsReadable(byte[] pdf)
    {
        ArgumentNullException.ThrowIfNull(pdf);
        string input = Temporary(pdf);
        string output = Path.Combine(Path.GetTempPath(), "vx-" + Guid.NewGuid().ToString("N") + ".pdf");

        try
        {
            DocumentOperation.LoadFile(input).Save(output);
            return new FileInfo(output).Length > 0;
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return false;
        }
        finally
        {
            File.Delete(input);
            File.Delete(output);
        }
    }

    public byte[] Merge(IReadOnlyList<byte[]> pdfs)
    {
        ArgumentNullException.ThrowIfNull(pdfs);

        if (pdfs.Count == 0)
        {
            throw new ArgumentException("Nothing to join.", nameof(pdfs));
        }

        List<string> inputs = pdfs.Select(Temporary).ToList();
        string output = Path.Combine(Path.GetTempPath(), "vx-" + Guid.NewGuid().ToString("N") + ".pdf");

        try
        {
            DocumentOperation operation = DocumentOperation.LoadFile(inputs[0]);

            foreach (string input in inputs.Skip(1))
            {
                operation = operation.MergeFile(input);
            }

            operation.Save(output);
            return File.ReadAllBytes(output);
        }
        finally
        {
            foreach (string input in inputs)
            {
                File.Delete(input);
            }

            File.Delete(output);
        }
    }

    private static string Temporary(byte[] content)
    {
        string path = Path.Combine(Path.GetTempPath(), "vx-" + Guid.NewGuid().ToString("N") + ".pdf");
        File.WriteAllBytes(path, content);
        return path;
    }
}
