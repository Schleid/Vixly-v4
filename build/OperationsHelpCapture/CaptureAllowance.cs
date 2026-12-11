using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Receiving;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Training;
using Vixly.Operations.Application.UseCases.Staff.GetOperationsMenu;
using Vixly.Operations.Web.Security;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureAllowance.cs
// PURPOSE:
// Supplies the normal signed-out allowance for empty task pages.
// RESPONSIBILITIES:
// - Satisfy component injection without registering infrastructure.
// IMPORTANT NOTES:
// - No trusted staff or tenant context exists; all ports refuse use.
// =========================================================
public static class CaptureAllowance
{
    public static OperationsAllowed Create(IHttpContextAccessor http)
    {
        ArgumentNullException.ThrowIfNull(http);
        OperationsOwnerCheck owner = new(CapturePort.Refuse<IOperationsUserRepository>());
        OperationsReceivingScope scope = new(CapturePort.Refuse<IOperationsLocationRepository>());
        OperationsBillingDesk desk = new(owner, scope, CapturePort.Refuse<IOperationsReceivingRepository>());
        GetOperationsMenuUseCase menu = new(owner, CapturePort.Refuse<IOperationsPlanFeatures>(),
            CapturePort.Refuse<IOperationsDashboardReader>(), desk, CapturePort.Refuse<IOperationsTrainingGate>());
        OperationsAllowed allowance = new(http, menu);
        // Fictional presentation allowance only. No signed-in identity, host,
        // authorization middleware or business handlers exist in this fixture.
        var sample = GetOperationsMenuResponse.Success(
            Vixly.Operations.Domain.Access.OperationsPermissions.All.ToHashSet(StringComparer.Ordinal), true, true);
        typeof(OperationsAllowed).GetField("_loaded", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(allowance, Task.FromResult(sample));
        return allowance;
    }
}
