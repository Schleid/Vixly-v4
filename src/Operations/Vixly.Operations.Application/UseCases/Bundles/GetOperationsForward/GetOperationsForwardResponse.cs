using Vixly.Operations.Application.Bundles;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Bundles.GetOperationsForward;

// =========================================================
// FILE: GetOperationsForwardResponse.cs
//
// PURPOSE:
// To forward (owner, 2026-11-05, H-10): the hubs the person works at, and what waits at the one shown, by town.
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsForwardResponse
{
    private GetOperationsForwardResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsWarehouse> Hubs { get; private init; } = Array.Empty<OperationsWarehouse>();

    public OperationsWarehouse? Here { get; private init; }

    public IReadOnlyList<OperationsForwardGroup> Groups { get; private init; } = Array.Empty<OperationsForwardGroup>();

    // At this hub: start a bundle for a town (manage bundles), plan a dispatch (manage dispatches).
    public bool CanManage { get; private init; }

    public bool CanDispatch { get; private init; }

    public IReadOnlyList<string> Types { get; private init; } = Array.Empty<string>();

    public OperationsWeightUnit WeightUnit { get; private init; }

    public IReadOnlyDictionary<string, decimal?> Divisors { get; private init; } = new Dictionary<string, decimal?>();

    public static GetOperationsForwardResponse Success(IReadOnlyList<OperationsWarehouse> hubs, OperationsWarehouse? here, IReadOnlyList<OperationsForwardGroup> groups, bool canManage,
        bool canDispatch, IReadOnlyList<string> types, OperationsWeightUnit weightUnit, IReadOnlyDictionary<string, decimal?> divisors) =>
        new()
        {
            Succeeded = true, Hubs = hubs, Here = here, Groups = groups, CanManage = canManage, CanDispatch = canDispatch, Types = types, WeightUnit = weightUnit, Divisors = divisors
        };

    public static GetOperationsForwardResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsForwardResponse { Error = error };
    }
}
