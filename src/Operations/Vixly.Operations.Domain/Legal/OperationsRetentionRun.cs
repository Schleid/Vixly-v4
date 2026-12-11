using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsRetentionRun.cs
//
// PURPOSE:
// One run of the company's data clean-up, with what it removed (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Record the counts of one run
//
// IMPORTANT NOTES:
// - Added, never changed
// - Waiting: closed accounts past their period that still have something open (a shipment, money owed, a claim)
// =========================================================
public sealed class OperationsRetentionRun : OperationsEntity
{
    private OperationsRetentionRun()
    {
    }

    private OperationsRetentionRun(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
    }

    public int Accounts { get; private set; }

    public int Waiting { get; private set; }

    public int Photos { get; private set; }

    public int Conversations { get; private set; }

    public int TextLog { get; private set; }

    public static OperationsRetentionRun Record(Guid tenantId, int accounts, int waiting, int photos, int conversations, int textLog, DateTimeOffset utcNow) =>
        new(tenantId, utcNow) { Accounts = accounts, Waiting = waiting, Photos = photos, Conversations = conversations, TextLog = textLog };
}
