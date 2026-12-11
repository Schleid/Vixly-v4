using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Usage;
using Vixly.Operations.Domain.Jobs;

namespace Vixly.Operations.Web.Hosting;

// =========================================================
// FILE: OperationsUsageCountsWorker.cs
//
// PURPOSE:
// Every hour: each company's daily counts to Control (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Find the companies that have staff
// - Run OperationsUsageCountsReport for each, in its own scope
// - Record the round in the job history (ops.usage.counts)
//
// IMPORTANT NOTES:
// - Without the Platform caller key nothing is sent (development without Platform)
// - One company failing never stops the others; a failed send is tried again next hour, and missed days are sent once Control asks for them
// =========================================================
public sealed class OperationsUsageCountsWorker : BackgroundService
{
    public const string JobName = "ops.usage.counts";

    public static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    private readonly IServiceScopeFactory _scopes;

    private readonly IConfiguration _configuration;

    private readonly TimeProvider _timeProvider;

    private readonly ILogger<OperationsUsageCountsWorker> _logger;

    // P-5: the jobs of a site start one after another.
    private readonly Vixly.Shared.Hosting.Jobs.VixlyJobStagger _stagger;

    public OperationsUsageCountsWorker(IServiceScopeFactory scopes, IConfiguration configuration, TimeProvider timeProvider, ILogger<OperationsUsageCountsWorker> logger,
        Vixly.Shared.Hosting.Jobs.VixlyJobStagger stagger)
    {
        _stagger = stagger ?? throw new ArgumentNullException(nameof(stagger));
        _scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrWhiteSpace(_configuration["OperationsPlatform:CallerPrivateKey"]))
        {
            _logger.LogWarning("No Platform caller key is set: usage counts are not sent.");
            return;
        }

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
                _logger.LogError(exception, "Usage counts round failed; it will run again.");
            }
        }
        while (await NextAsync(timer, stoppingToken));
    }

    // One round over every company; returns the days Control accepted. Public for the tests.
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<Guid> tenants;

        await using (AsyncServiceScope system = _scopes.CreateAsyncScope())
        {
            system.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            tenants = await system.ServiceProvider.GetRequiredService<IOperationsUsageCounter>().ListTenantsAsync(cancellationToken);
        }

        int sent = 0;
        int failed = 0;

        foreach (Guid tenantId in tenants)
        {
            try
            {
                await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
                int accepted = await scope.ServiceProvider.GetRequiredService<OperationsUsageCountsReport>().RunAsync(tenantId, utcNow, cancellationToken);

                if (accepted == 0)
                {
                    failed++;
                }

                sent += accepted;
            }
            catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                failed++;
                _logger.LogError(exception, "Usage counts round failed for tenant {TenantId}; it will be tried again.", tenantId);
            }
        }

        await using (AsyncServiceScope record = _scopes.CreateAsyncScope())
        {
            record.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            OperationsJobRun run = OperationsJobRun.Start(JobName, utcNow);
            run.Finish(tenants.Count, failed, failed > 0 ? "ops.usage.counts_failed" : null, _timeProvider.GetUtcNow());
            record.ServiceProvider.GetRequiredService<IOperationsJobRunRepository>().Add(run);
            await record.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(cancellationToken);
        }

        return sent;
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
