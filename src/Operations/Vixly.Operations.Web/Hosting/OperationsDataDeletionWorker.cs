using Vixly.Operations.Application.Deletions;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Jobs;

namespace Vixly.Operations.Web.Hosting;

// =========================================================
// FILE: OperationsDataDeletionWorker.cs
//
// PURPOSE:
// Runs the deletions of closed companies’ data that Control asked for (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Every minute: one round for each company with a deletion to run, in its own scope
//
// IMPORTANT NOTES:
// - One company’s failure never stops the others; it runs again a minute later
// - Each round is in the job history (ops.deletions)
// =========================================================
public sealed class OperationsDataDeletionWorker : BackgroundService
{
    public const string JobName = "ops.deletions";

    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopes;

    private readonly TimeProvider _timeProvider;

    private readonly ILogger<OperationsDataDeletionWorker> _logger;

    private readonly Vixly.Shared.Hosting.Jobs.VixlyJobStagger _stagger;

    public OperationsDataDeletionWorker(IServiceScopeFactory scopes, TimeProvider timeProvider, ILogger<OperationsDataDeletionWorker> logger, Vixly.Shared.Hosting.Jobs.VixlyJobStagger stagger)
    {
        _scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _stagger = stagger ?? throw new ArgumentNullException(nameof(stagger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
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
                _logger.LogError(exception, "The data deletion round failed; it runs again in a minute.");
            }
        }
        while (await NextAsync(timer, stoppingToken));
    }

    // One round; public for the tests.
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Guid> tenants;

        await using (AsyncServiceScope system = _scopes.CreateAsyncScope())
        {
            system.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            tenants = await system.ServiceProvider.GetRequiredService<IOperationsDataDeletionRepository>().ListTenantsWithWorkAsync(cancellationToken);
        }

        if (tenants.Count == 0)
        {
            return 0;
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        int done = 0;
        int failed = 0;

        foreach (Guid tenantId in tenants)
        {
            try
            {
                await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
                done += await scope.ServiceProvider.GetRequiredService<OperationsDataDeletions>().RunAsync(tenantId, cancellationToken) ? 1 : 0;
            }
            catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                failed++;
                _logger.LogError(exception, "The data deletion of tenant {TenantId} failed this round.", tenantId);
            }
        }

        await using (AsyncServiceScope record = _scopes.CreateAsyncScope())
        {
            record.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            OperationsJobRun run = OperationsJobRun.Start(JobName, utcNow);
            run.Finish(done, failed, failed > 0 ? "ops.deletions.failed" : null, _timeProvider.GetUtcNow());
            record.ServiceProvider.GetRequiredService<IOperationsJobRunRepository>().Add(run);
            await record.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(cancellationToken);
        }

        return done;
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
