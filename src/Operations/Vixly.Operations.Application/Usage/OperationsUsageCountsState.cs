namespace Vixly.Operations.Application.Usage;

// =========================================================
// FILE: OperationsUsageCountsState.cs
//
// PURPOSE:
// Remembers, for the life of the site, whether Control last said it counts customers (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Keep the last answer so customers are counted only when Control asks for them
//
// IMPORTANT NOTES:
// - Registered once per site; starts at "not counted", so after a start-up customers are counted only once Control has said so
// - One setting for every company: Control turns customer counts on for all at once
// =========================================================
public sealed class OperationsUsageCountsState
{
    private int _countCustomers;

    public bool CountCustomers => Volatile.Read(ref _countCustomers) == 1;

    public void Remember(bool countCustomers) => Volatile.Write(ref _countCustomers, countCustomers ? 1 : 0);
}
