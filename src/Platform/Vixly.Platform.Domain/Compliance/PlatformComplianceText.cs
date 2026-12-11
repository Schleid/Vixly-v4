using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformComplianceText.cs
//
// PURPOSE:
// Trims and checks the free text of the compliance records (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Required and optional text with a maximum length
// - A web link (https or http) or nothing
// - A file: PDF, PNG or JPEG under the size limit, checked by its first bytes
//
// IMPORTANT NOTES:
// - Throws DomainException with the record's code
// =========================================================
public static class PlatformComplianceText
{
    public static string Required(string? value, int max, Vixly.Shared.Kernel.Errors.Error missing)
    {
        string text = value?.Trim() ?? string.Empty;

        if (text.Length == 0)
        {
            throw new DomainException(missing);
        }

        return text.Length <= max ? text : throw new DomainException(PlatformComplianceErrors.TextTooLong);
    }

    public static string? Optional(string? value, int max)
    {
        string? text = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        return text is null || text.Length <= max ? text : throw new DomainException(PlatformComplianceErrors.TextTooLong);
    }

    public static string? Link(string? value)
    {
        string? text = Optional(value, PlatformComplianceLimits.LinkMaxLength);

        if (text is null)
        {
            return null;
        }

        return Uri.TryCreate(text, UriKind.Absolute, out Uri? uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? text
            : throw new DomainException(PlatformComplianceErrors.LinkInvalid);
    }

    public static void File(string? name, string? contentType, byte[]? content)
    {
        bool pdf = contentType == "application/pdf" && content is { Length: > 4 } && content[0] == (byte)'%' && content[1] == (byte)'P';
        bool png = contentType == "image/png" && content is { Length: > 8 } && content[0] == 0x89 && content[1] == 0x50;
        bool jpeg = contentType == "image/jpeg" && content is { Length: > 3 } && content[0] == 0xFF && content[1] == 0xD8;

        if ((!pdf && !png && !jpeg) || string.IsNullOrWhiteSpace(name) || name.Trim().Length > PlatformComplianceLimits.FileNameMaxLength
            || content!.Length > PlatformComplianceLimits.MaxFileMegabytes * 1024 * 1024)
        {
            throw new DomainException(PlatformComplianceErrors.FileInvalid);
        }
    }
}
