using System.Globalization;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Resources;

namespace Vixly.Operations.Web.Components.DoorPickup;

// =========================================================
// FILE: DoorPickupWords.cs
//
// PURPOSE:
// Words the door pickup pages and the website share (door pickup design 2026-12-01).
//
// RESPONSIBILITIES:
// - Name an area’s days
// - Say what a pickup costs
// - Write a window
//
// IMPORTANT NOTES:
// - Text comes from OperationsText (L-10); amounts in the current culture with the company’s currency code
// =========================================================
public static class DoorPickupWords
{
    public static string Days(IStringLocalizer<OperationsText> text, OperationsCollectionWeekdays days)
    {
        ArgumentNullException.ThrowIfNull(text);

        return days == OperationsCollectionWeekdays.None
            ? text["ui.door_pickup.days_none"].Value
            : string.Join(", ", OperationsCollectionWeekdaysOf.Week.Where(day => days.HasFlag(day)).Select(day => text["ui.door_pickup.day." + day].Value));
    }

    public static string Fee(IStringLocalizer<OperationsText> text, OperationsCollectionFee fee, decimal amount, int? freeFrom, string currencyCode)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (fee == OperationsCollectionFee.Free)
        {
            return text["ui.door_pickup.fee_free"].Value;
        }

        string money = amount.ToString("N2", CultureInfo.CurrentCulture) + " " + currencyCode;
        string said = Vixly.Shared.Localization.VixlyText.Format(text, fee == OperationsCollectionFee.PerPiece ? "ui.door_pickup.fee_per_piece" : "ui.door_pickup.fee_per_pickup",
            "amount", money);
        return freeFrom is { } pieces
            ? said + " · " + Vixly.Shared.Localization.VixlyText.Format(text, "ui.door_pickup.fee_free_from", "pieces", pieces.ToString(CultureInfo.CurrentCulture))
            : said;
    }

    public static string Window(TimeOnly from, TimeOnly to) =>
        from.ToString("t", CultureInfo.CurrentCulture) + " – " + to.ToString("t", CultureInfo.CurrentCulture);
}
