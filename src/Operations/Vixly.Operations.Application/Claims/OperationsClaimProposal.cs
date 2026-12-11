using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsClaimProposal.cs
//
// PURPOSE:
// A claim Vixly proposes the company makes on the case (Slice 5B step 2 (built 2026-11-06), design section 5: which claims Vixly proposes).
//
// RESPONSIBILITIES:
// - The party, the policy, the name, the amount and the notice deadline
//
// IMPORTANT NOTES:
// - The handler adds it, changes it or leaves it
// =========================================================
public sealed record OperationsClaimProposal(OperationsClaimRecoveryParty Party, Guid? PolicyId, string PartyName, decimal Asked, DateOnly? NoticeBy);
