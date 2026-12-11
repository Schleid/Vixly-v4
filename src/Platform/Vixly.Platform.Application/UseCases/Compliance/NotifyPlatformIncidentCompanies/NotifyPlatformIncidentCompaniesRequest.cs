namespace Vixly.Platform.Application.UseCases.Compliance.NotifyPlatformIncidentCompanies;

// =========================================================
// FILE: NotifyPlatformIncidentCompaniesRequest.cs
//
// PURPOSE:
// Tells every affected company not yet told, with the text the legal team wrote (owner, 2026-12-03, DPA §8).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class NotifyPlatformIncidentCompaniesRequest
{
    public Guid IncidentId { get; init; }

    public string? Text { get; init; }
}
