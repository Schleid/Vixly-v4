using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Jobs;

namespace Vixly.Operations.Web.Hosting;

// =========================================================
// FILE: OperationsRetentionWorker.cs
//
// PURPOSE:
// The nightly clean-up of each company's data past its keeping periods (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Find the companies that set a period (system scope)
// - For each, in its own scope, apply the periods once a day (OperationsRetentionCleanup)
// - Record the run (ADR-0019 job runs)
//
// IMPORTANT NOTES:
// - Ticks every hour so a restart on shared hosting never skips a night; a company runs at most once in 20 hours
// - A failed company is logged and tried again at the next tick
// =========================================================
public sealed class OperationsRetentionWorker : BackgroundService
{
    public const string JobName = "ops.legal.retention";

    public static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    private readonly IServiceScopeFactory _scopes;

    private readonly TimeProvider _timeProvider;

    private readonly ILogger<OperationsRetentionWorker> _logger;

    // P-5: the jobs of a site start one after another.
    private readonly Vixly.Shared.Hosting.Jobs.VixlyJobStagger _stagger;

    public OperationsRetentionWorker(IServiceScopeFactory scopes, TimeProvider timeProvider, ILogger<OperationsRetentionWorker> logger, Vixly.Shared.Hosting.Jobs.VixlyJobStagger stagger)
    {
        _stagger = stagger ?? throw new ArgumentNullException(nameof(stagger));
        _scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // One round over every company that set a period; public for the tests. Returns the records removed.
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<Guid> tenants;

        await using (AsyncServiceScope system = _scopes.CreateAsyncScope())
        {
            system.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            tenants = await system.ServiceProvider.GetRequiredService<IOperationsRetentionStore>().TenantsWithPeriodsAsync(cancellationToken);
        }

        int removed = 0;
        int failed = 0;

        foreach (Guid tenantId in tenants)
        {
            try
            {
                await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
                removed += (await scope.ServiceProvider.GetRequiredService<OperationsRetentionCleanup>().RunAsync(tenantId, utcNow, cancellationToken))?.Total ?? 0;
            }
            catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                failed++;
                _logger.LogError(exception, "Data clean-up failed for tenant {TenantId}; it will be tried again.", tenantId);
            }
        }

        if (tenants.Count > 0)
        {
            await using AsyncServiceScope record = _scopes.CreateAsyncScope();
            record.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            OperationsJobRun run = OperationsJobRun.Start(JobName, utcNow);
            run.Finish(removed, failed, failed > 0 ? "ops.legal.retention_failed" : null, _timeProvider.GetUtcNow());
            record.ServiceProvider.GetRequiredService<IOperationsJobRunRepository>().Add(run);
            await record.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(cancellationToken);
        }

        return removed;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // P-5 (owner, 2026-11-04): not every job at the same moment as the first visitor after a start-up.
        await _stagger.WaitTurnAsync(stoppingToken);

        using PeriodicTimer timer = new(Interval);

        do
        {
            try
            {
                await RunAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Data clean-up round failed; it will run again.");
            }
        }
        while (await NextAsync(timer, stoppingToken));
    }

    private static async Task<bool> NextAsync(PeriodicTimer timer, CancellationToken stoppingToken)
    {
        try
        {
            return await timer.WaitForNextTickAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return false;
        }
    }
}
