using Microsoft.AspNetCore.Components.Forms;
using Vixly.Platform.Domain.Compliance;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: ComplianceFiles.cs
//
// PURPOSE:
// Reads a file the legal team picks for a data request or incident record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Read the picked file within the size limit
//
// IMPORTANT NOTES:
// - The domain checks the type by its first bytes; null when too large
// =========================================================
public static class ComplianceFiles
{
    public static async Task<(string Name, string ContentType, byte[] Content)?> ReadAsync(IBrowserFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        long limit = PlatformComplianceLimits.MaxFileMegabytes * 1024L * 1024L;

        if (file.Size > limit)
        {
            return null;
        }

        using MemoryStream buffer = new();
        await using Stream stream = file.OpenReadStream(limit);
        await stream.CopyToAsync(buffer);
        return (file.Name, file.ContentType, buffer.ToArray());
    }
}
