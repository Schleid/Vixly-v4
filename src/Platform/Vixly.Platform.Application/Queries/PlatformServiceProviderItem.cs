using Vixly.Platform.Domain.Compliance;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformServiceProviderItem.cs
//
// PURPOSE:
// One service provider in the register, with its objections (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformServiceProviderItem(
    Guid Id,
    string Name,
    string Purpose,
    string? DataReceived,
    string Country,
    PlatformProviderAccount Account,
    string? ContractLink,
    bool ProcessesCompanyData,
    DateOnly StartsOn,
    DateOnly? EndsOn,
    DateTimeOffset? NoticeSentUtc,
    IReadOnlyList<PlatformProviderObjectionItem> Objections);
