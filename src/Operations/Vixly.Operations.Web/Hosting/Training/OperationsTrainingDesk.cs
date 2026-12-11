using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Training;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingDesk.cs
//
// PURPOSE:
// Loads and resets a training company's data (owner, 2026-11-06, T-2 to T-5), in the background, one run at a time.
//
// RESPONSIBILITIES:
// - Refuse unless the gate is open (staging, tagged `training`) and the person is the company's administrator
// - Load only an empty company; reset only when the person types the company's address
// - Run the reset then the story, and keep how it ended for the Training data page
//
// IMPORTANT NOTES:
// - Registered only when Operations.Web runs as Staging (OperationsTrainingRegistration)
// - Both actions are in the company's activity history
// =========================================================
public sealed class OperationsTrainingDesk
{
    // The reset's own login, set on staging only (environment variable ConnectionStrings__OperationsTrainingReset).
    public const string ResetConnectionName = "OperationsTrainingReset";

    private readonly ConcurrentDictionary<Guid, OperationsTrainingRun> _runs = new();

    // Owner, 2026-12-10: how long the last finished load or reset took, per company, for the time left.
    private readonly ConcurrentDictionary<(Guid Tenant, bool Reset), TimeSpan> _took = new();

    // The plan's modules and features the story fills; a plan that leaves one out would stop the load halfway (owner, 2026-12-10).
    public static IReadOnlyList<string> NeededModules => Vixly.Operations.Application.Plans.OperationsPlanModules.All;

    private readonly IServiceScopeFactory _scopes;

    private readonly IOperationsTrainingGate _gate;

    private readonly TimeProvider _clock;

    private readonly ILogger<OperationsTrainingDesk> _logger;

    public OperationsTrainingDesk(IServiceScopeFactory scopes, IOperationsTrainingGate gate, TimeProvider clock, ILogger<OperationsTrainingDesk> logger)
    {
        _scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public OperationsTrainingRun? Last(Guid tenantId) => _runs.TryGetValue(tenantId, out OperationsTrainingRun? run) ? run : null;

    // Whether the person may use the page at all: the gate, and company-wide settings and role-permission rights.
    public async Task<(Error? Refused, string Slug, bool Empty)> OpenAsync(OperationsAuthorizationContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.TenantId is not { } tenantId || !await _gate.IsOpenAsync(tenantId, cancellationToken))
        {
            return (OperationsTrainingErrors.Closed, string.Empty, false);
        }

        await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);

        if (await scope.ServiceProvider.GetRequiredService<OperationsOwnerCheck>().LoadAsync(context, cancellationToken) is not { } access
            || !access.HasTenantWide(OperationsPermissions.SettingsEdit) || !access.HasTenantWide(OperationsPermissions.RolesEditPermissions))
        {
            return (OperationsTrainingErrors.NotAllowed, string.Empty, false);
        }

        string slug = (await scope.ServiceProvider.GetRequiredService<IOperationsPlatformClient>().GetTenantAsync(tenantId, cancellationToken))?.Slug ?? string.Empty;
        OperationsDbContext data = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        bool empty = !await data.Shipments.AnyAsync(cancellationToken) && !await data.Customers.AnyAsync(item => !item.IsCompanyAccount, cancellationToken);
        return (null, slug, empty);
    }

    public async Task<Error?> StartAsync(OperationsAuthorizationContext context, bool reset, string? typedSlug, CancellationToken cancellationToken, string? website = null)
    {
        (Error? refused, string slug, bool empty) = await OpenAsync(context, cancellationToken);

        if (refused is not null)
        {
            return refused;
        }

        if (reset ? !string.Equals(typedSlug?.Trim(), slug, StringComparison.OrdinalIgnoreCase) || slug.Length == 0 : !empty)
        {
            return reset ? OperationsTrainingErrors.SlugMismatch : OperationsTrainingErrors.NotEmpty;
        }

        // Checked before anything is emptied: a load that stops halfway leaves the company with little data.
        if ((await MissingAsync(context.RequiredTenantId, cancellationToken)).Count > 0)
        {
            return OperationsTrainingErrors.PlanMissing;
        }

        Guid tenantId = context.RequiredTenantId;
        OperationsTrainingRun run = new(reset, context.UserId ?? Guid.Empty, OperationsRealTime.Now(_clock))
        {
            Expected = _took.TryGetValue((context.RequiredTenantId, reset), out TimeSpan took) ? took : null
        };

        if (Last(tenantId) is { Running: true } || !_runs.AddOrUpdate(tenantId, run, (_, current) => current.Running ? current : run).Equals(run))
        {
            return OperationsTrainingErrors.Running;
        }

        _logger.LogInformation("Training data: {Action} started for company {TenantId} by {UserId}.", reset ? "reset" : "load", tenantId, context.UserId);
        run.Work = Task.Run(() => RunAsync(run, tenantId, slug, website), CancellationToken.None);
        return null;
    }

    // The modules the story needs that the company's plan leaves out (the codes of OperationsPlanModules).
    public async Task<IReadOnlyList<string>> MissingAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
        Vixly.Operations.Application.Ports.OperationsPlanFeatures features = await scope.ServiceProvider
            .GetRequiredService<Vixly.Operations.Application.Ports.IOperationsPlanFeatures>().GetAsync(tenantId, cancellationToken);
        return NeededModules.Where(module => !features.Includes(module)).ToList();
    }

    private async Task RunAsync(OperationsTrainingRun run, Guid tenantId, string slug, string? website)
    {
        try
        {
            await AuditAsync(tenantId, run, run.Reset ? "ops.training.reset_started" : "ops.training.load_started");

            // A reset empties first; so does a load into a company left half-filled by a load that stopped (owner, 2026-12-10).
            await using (AsyncServiceScope scope = _scopes.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
                OperationsTrainingReset reset = new(scope.ServiceProvider.GetRequiredService<OperationsDbContext>(), tenantId, run.ByUserId,
                    scope.ServiceProvider.GetRequiredService<IConfiguration>().GetConnectionString(ResetConnectionName), run.Emptying);

                if (run.Reset || await reset.HasLeftoversAsync(CancellationToken.None))
                {
                    _logger.LogInformation("Training data: emptying company {TenantId} first ({Why}).", tenantId, run.Reset ? "reset" : "left by a load that stopped");
                    await reset.RunAsync(CancellationToken.None);
                }
            }

            System.Diagnostics.Stopwatch chapterTime = System.Diagnostics.Stopwatch.StartNew();
            string? previous = null;
            OperationsTrainingStory story = new(new OperationsTrainingSteps(_scopes, _clock, tenantId, slug, website))
            {
                Progress = (chapter, step, steps, done) =>
                {
                    if (previous is not null)
                    {
                        _logger.LogInformation("Training data: chapter {Chapter} took {Seconds:0.0} s.", previous, chapterTime.Elapsed.TotalSeconds);
                    }

                    previous = chapter;
                    chapterTime.Restart();
                    run.Loading(chapter, step, steps, done);
                }
            };
            await story.RunAsync(CancellationToken.None);
            run.Finished(story.Customers, story.Shipments, story.Logins, OperationsRealTime.Now(_clock));

            if (run.Took is { } took)
            {
                _took[(tenantId, run.Reset)] = took;
            }

            await AuditAsync(tenantId, run, "ops.training.loaded");
            _logger.LogInformation("Training data: loaded for company {TenantId}: {Customers} customers, {Shipments} shipments.", tenantId, story.Customers, story.Shipments);
        }
        catch (OperationsTrainingStopped stopped)
        {
            run.Stopped(stopped.Step, stopped.Code, OperationsRealTime.Now(_clock));
            _logger.LogWarning("Training data: stopped for company {TenantId} at {Step}: {Code}.", tenantId, stopped.Step, stopped.Code);
        }
        catch (Exception exception)
        {
            // The story's own line that met it, and the rule's code when a rule refused.
            string where = OperationsTrainingWhere.Find(exception.StackTrace);
            run.Stopped(where, exception is Vixly.Shared.Kernel.Domain.DomainException domain ? domain.Error.Code : exception.GetType().Name + ": " + exception.Message,
                OperationsRealTime.Now(_clock));
            _logger.LogError(exception, "Training data: failed for company {TenantId}.", tenantId);
        }
        finally
        {
            OperationsTrainingClock.Now();
        }
    }

    private async Task AuditAsync(Guid tenantId, OperationsTrainingRun run, string action)
    {
        await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
        scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Audit.OperationsAuditTrail>().Record(run.ByUserId, action, "OperationsTenant", tenantId);
        await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
