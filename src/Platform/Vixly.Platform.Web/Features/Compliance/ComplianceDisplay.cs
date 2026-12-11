using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.UI.Primitives;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: ComplianceDisplay.cs
//
// PURPOSE:
// Text keys and badges of the legal workspace (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Map the record values to their texts and badges
//
// IMPORTANT NOTES:
// - Keys live in PlatformText (ui.compliance.*)
// =========================================================
public static class ComplianceDisplay
{
    public static string AccountKey(PlatformProviderAccount account) => "ui.compliance.account." + account.ToString().ToLowerInvariant();

    public static string ChannelKey(PlatformDataRequestChannel channel) => "ui.compliance.channel." + channel.ToString().ToLowerInvariant();

    public static string KindKey(PlatformDataRequestKind kind) => "ui.compliance.request_kind." + kind.ToString().ToLowerInvariant();

    public static string StatusKey(PlatformDataRequestStatus status) => "ui.compliance.request_status." + status.ToString().ToLowerInvariant();

    public static string EntryKey(PlatformComplianceEntryKind kind) => "ui.compliance.entry." + kind.ToString().ToLowerInvariant();

    public static VxBadgeStatus Badge(PlatformDataRequestStatus status, bool overdue) => overdue ? VxBadgeStatus.Danger : status switch
    {
        PlatformDataRequestStatus.Open => VxBadgeStatus.Warning,
        PlatformDataRequestStatus.Forwarded => VxBadgeStatus.Info,
        PlatformDataRequestStatus.Answered => VxBadgeStatus.Success,
        _ => VxBadgeStatus.Deactivated
    };

    public static string Date(DateOnly? value) => value?.ToString("d", System.Globalization.CultureInfo.CurrentCulture) ?? "-";

    public static DateOnly? ParseDate(string? value) => DateOnly.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out DateOnly day) ? day : null;
}
