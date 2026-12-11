namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingLogin.cs
//
// PURPOSE:
// A fictional customer trainees sign in as on the customer portal (owner, 2026-11-06, T-7).
//
// RESPONSIBILITIES:
// - Carry the name, email and the password made for this load
//
// IMPORTANT NOTES:
// - Shown once, to the administrator who ran the load, then forgotten (OperationsTrainingRun)
// =========================================================
public sealed record OperationsTrainingLogin(string Name, string Email, string Password);
