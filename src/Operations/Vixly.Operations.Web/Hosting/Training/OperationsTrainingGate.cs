using Microsoft.Extensions.Caching.Memory;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Training;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingGate.cs
//
// PURPOSE:
// Staging's training gate (owner, 2026-11-06, T-3): open for a company Control tags `training`.
//
// RESPONSIBILITIES:
// - Ask Control for the company's address, then whether it carries the tag
// - Remember the answer a minute, so the menu does not ask on every page
//
// IMPORTANT NOTES:
// - Registered only when Operations.Web runs as Staging (OperationsTrainingSetup)
// - Control unreachable: closed
// =========================================================
public sealed class OperationsTrainingGate : IOperationsTrainingGate
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(1);

    private readonly IOperationsPlatformClient _platform;

    private readonly IMemoryCache _cache;

    private readonly ILogger<OperationsTrainingGate> _logger;

    public OperationsTrainingGate(IOperationsPlatformClient platform, IMemoryCache cache, ILogger<OperationsTrainingGate> logger)
    {
        _platform = platform ?? throw new ArgumentNullException(nameof(platform));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> IsOpenAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        string key = "vixly:training-gate:" + tenantId.ToString("N");

        if (_cache.TryGetValue(key, out bool known))
        {
            return known;
        }

        bool open;

        try
        {
            OperationsTenantAccount? account = await _platform.GetTenantAsync(tenantId, cancellationToken);
            open = account is not null && (await _platform.GetPortalAsync(account.Slug, cancellationToken)) is { Found: true, Training: true } answer && answer.TenantId == tenantId;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(exception, "Training data: Control did not answer for company {TenantId}; the page stays closed.", tenantId);
            open = false;
        }

        _cache.Set(key, open, Lifetime);
        return open;
    }
}
