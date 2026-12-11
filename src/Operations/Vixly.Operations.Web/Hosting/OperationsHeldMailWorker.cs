using Vixly.Operations.Application.Mail;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Jobs;

namespace Vixly.Operations.Web.Hosting;

// =========================================================
// FILE: OperationsHeldMailWorker.cs
//
// PURPOSE:
// Every 5 minutes: emails held for a company's failing mail server are tried again, and its administrators are told (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Find the companies with a failing server due a try or an alert, or with emails held while their server is no longer used, in a system scope
// - For each, in its own scope: its portal address from Platform (the settings link in the alert), then OperationsHeldMailDesk
// - Record the run (ADR-0019 job runs)
//
// IMPORTANT NOTES:
// - A failing server is tried every 15 minutes (the desk keeps the time); expired emails are dropped
// - A failed company is logged and tried again next round
// =========================================================
public sealed class OperationsHeldMailWorker : BackgroundService
{
    public const string JobName = "ops.mail.held";

    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopes;

    private readonly TimeProvider _timeProvider;

    private readonly ILogger<OperationsHeldMailWorker> _logger;

    private readonly Vixly.Shared.Hosting.Jobs.VixlyJobStagger _stagger;

    public OperationsHeldMailWorker(IServiceScopeFactory scopes, TimeProvider timeProvider, ILogger<OperationsHeldMailWorker> logger, Vixly.Shared.Hosting.Jobs.VixlyJobStagger stagger)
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
                _logger.LogError(exception, "Held email round failed; it will run again.");
            }
        }
        while (await NextAsync(timer, stoppingToken));
    }

    // One round over every company concerned; public for the tests.
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<Guid> tenants;

        await using (AsyncServiceScope system = _scopes.CreateAsyncScope())
        {
            system.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            tenants = await system.ServiceProvider.GetRequiredService<IOperationsCompanyMailRepository>().ListTenantsToRunAsync(utcNow, cancellationToken);
        }

        if (tenants.Count == 0)
        {
            return 0;
        }

        int sent = 0;
        int failed = 0;

        foreach (Guid tenantId in tenants)
        {
            try
            {
                await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
                IServiceProvider services = scope.ServiceProvider;
                string slug = (await services.GetRequiredService<IOperationsPlatformClient>().GetTenantAsync(tenantId, cancellationToken))?.Slug ?? string.Empty;
                services.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
                sent += await services.GetRequiredService<OperationsHeldMailDesk>().RunAsync(tenantId, slug, utcNow, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                failed++;
                _logger.LogError(exception, "Held emails failed for tenant {TenantId}; they will be tried again.", tenantId);
            }
        }

        await using (AsyncServiceScope record = _scopes.CreateAsyncScope())
        {
            record.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            OperationsJobRun run = OperationsJobRun.Start(JobName, utcNow);
            run.Finish(sent, failed, failed > 0 ? "ops.mail.held_failed" : null, _timeProvider.GetUtcNow());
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
