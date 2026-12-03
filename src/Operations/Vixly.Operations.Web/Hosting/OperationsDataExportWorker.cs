using Vixly.Operations.Application.Exports;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Jobs;

namespace Vixly.Operations.Web.Hosting;

// =========================================================
// FILE: OperationsDataExportWorker.cs
//
// PURPOSE:
// Prepares the company data exports in the background (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Every minute: for each company with an export waiting or a file to delete, run OperationsDataExports
// - Record the round (ops.exports) when it did something
//
// IMPORTANT NOTES:
// - One company at a time, so the server is never loaded
// - One company failing never stops the others
// =========================================================
public sealed class OperationsDataExportWorker : BackgroundService
{
    public const string JobName = "ops.exports";

    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopes;

    private readonly TimeProvider _timeProvider;

    private readonly ILogger<OperationsDataExportWorker> _logger;

    private readonly Vixly.Shared.Hosting.Jobs.VixlyJobStagger _stagger;

    public OperationsDataExportWorker(IServiceScopeFactory scopes, TimeProvider timeProvider, ILogger<OperationsDataExportWorker> logger, Vixly.Shared.Hosting.Jobs.VixlyJobStagger stagger)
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
                _logger.LogError(exception, "The data export round failed; it runs again in a minute.");
            }
        }
        while (await NextAsync(timer, stoppingToken));
    }

    // One round; public for the tests.
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<Guid> tenants;

        await using (AsyncServiceScope system = _scopes.CreateAsyncScope())
        {
            system.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            tenants = await system.ServiceProvider.GetRequiredService<IOperationsDataExportRepository>().ListTenantsWithWorkAsync(utcNow, cancellationToken);
        }

        if (tenants.Count == 0)
        {
            return 0;
        }

        int done = 0;
        int failed = 0;

        foreach (Guid tenantId in tenants)
        {
            try
            {
                await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
                IServiceProvider services = scope.ServiceProvider;

                if (await services.GetRequiredService<IOperationsPlatformClient>().GetTenantAsync(tenantId, cancellationToken) is not { Slug.Length: > 0 } account)
                {
                    continue;
                }

                services.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
                done += await services.GetRequiredService<OperationsDataExports>().RunAsync(tenantId, account.Slug, utcNow, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                failed++;
                _logger.LogError(exception, "The data export of tenant {TenantId} failed.", tenantId);
            }
        }

        await using (AsyncServiceScope record = _scopes.CreateAsyncScope())
        {
            record.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            OperationsJobRun run = OperationsJobRun.Start(JobName, utcNow);
            run.Finish(done, failed, failed > 0 ? "ops.exports.failed" : null, _timeProvider.GetUtcNow());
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
