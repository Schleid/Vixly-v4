namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: PlatformBillingMailNote.cs
//
// PURPOSE:
// What an invoice email adds for a trial (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - None: the usual email; Trial: nothing is charged before the due date; TrialReminder: the same, as a reminder
//
// IMPORTANT NOTES:
// - Chosen by PlatformBillingDocumentMailHandler; the wording is in the email texts
// =========================================================
public enum PlatformBillingMailNote
{
    None = 0,
    Trial = 1,
    TrialReminder = 2
}
