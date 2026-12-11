namespace Vixly.Platform.Application.UseCases.Legal.GetPublicLegalVersions;

// =========================================================
// FILE: GetPublicLegalVersionsRequest.cs
//
// PURPOSE:
// Lists the published and earlier versions of the Terms for the public legal page (owner, 2026-12-03, audit A1).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetPublicLegalVersionsRequest
{
    // Reserved for paging later; every version is returned today.
    public int Take { get; init; } = 50;
}
