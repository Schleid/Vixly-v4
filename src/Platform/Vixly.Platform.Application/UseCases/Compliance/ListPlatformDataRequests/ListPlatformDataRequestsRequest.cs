namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformDataRequests;

// =========================================================
// FILE: ListPlatformDataRequestsRequest.cs
//
// PURPOSE:
// Pages the data requests that reached TechCrafters (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListPlatformDataRequestsRequest
{
    public Vixly.Platform.Domain.Compliance.PlatformDataRequestStatus? Status { get; init; }

    public bool OverdueOnly { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 25;
}
