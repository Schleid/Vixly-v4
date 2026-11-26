using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsPlanPreview.cs
//
// PURPOSE:
// A previewed plan or licence change, shown with its confirm form (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Carry what was asked and Platform's quote for it
//
// IMPORTANT NOTES:
// - Nothing is changed until the confirm form is sent with a second-factor code
// =========================================================
public sealed record OperationsPlanPreview(Guid PlanId, string Term, int Licences, OperationsPlanQuote Quote);
