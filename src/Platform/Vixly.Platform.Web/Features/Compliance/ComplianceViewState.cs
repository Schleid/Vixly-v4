using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: ComplianceViewState.cs
//
// PURPOSE:
// What every legal workspace page shares (owner, 2026-12-03): loaded, the last success, a pending second factor, the last refusal.
//
// RESPONSIBILITIES:
// - Base of the pages' states
//
// IMPORTANT NOTES:
// - Immutable records; a new state per change
// =========================================================
public abstract record ComplianceViewState(bool Loaded, string? DoneKey, bool StepUpPending, Error? Error);
