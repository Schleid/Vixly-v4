using Vixly.Operations.Application.Training;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingRegistration.cs
//
// PURPOSE:
// Training data exists on staging only (owner, 2026-11-06, T-2).
//
// RESPONSIBILITIES:
// - On Staging: the training clock, the gate that asks Control for the `training` tag, the desk and its page
// - Anywhere else: nothing (the gate stays closed, the page is not mapped)
//
// IMPORTANT NOTES:
// - Called before the infrastructure is added, so the training clock is the one TimeProvider of a staging site
// =========================================================
public static class OperationsTrainingRegistration
{
    public static bool On(IHostEnvironment environment) => (environment ?? throw new ArgumentNullException(nameof(environment))).IsStaging();

    public static void Add(IServiceCollection services, IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(services);

        if (!On(environment))
        {
            return;
        }

        services.AddSingleton<TimeProvider>(OperationsTrainingClock.Instance);
        services.AddSingleton<IOperationsTrainingGate, OperationsTrainingGate>();
        services.AddSingleton<OperationsTrainingDesk>();
    }
}
