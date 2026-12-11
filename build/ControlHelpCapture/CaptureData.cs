using System.Reflection;
using System.Runtime.CompilerServices;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.UseCases.Licensing;
using Vixly.Platform.Application.UseCases.Subscriptions;
using Vixly.Platform.Domain.Licensing;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Web.Features.Licensing;
using Vixly.Platform.Web.Features.Subscriptions;
using Vixly.Shared.UI.Presenters;

namespace Vixly.ControlHelpCapture;

// =========================================================
// FILE: CaptureData.cs
// PURPOSE:
// Supplies explicit fictional licence presentation states.
// RESPONSIBILITIES:
// - Initialize read-only display presenters without live ports.
// IMPORTANT NOTES:
// - Reflection belongs only to this development fixture.
// - No action dependencies exist; never invoke action handlers.
// =========================================================
public static class CaptureData
{
    public static readonly Guid Id = Guid.Parse("44444444-4444-4444-8444-444444444444");
    public static readonly DateTimeOffset Now = new(2026, 11, 19, 12, 0, 0, TimeSpan.Zero);

    public static PlatformDeviceItem Device(PlatformDeviceStatus status) => new(Id, Id, "Bluewater Shipping Demo", "D-DEMO-001", "Warehouse packing PC",
        PlatformDeviceKind.Pc, PlatformDeviceProof.KeyPair, status, true, PlatformDeviceReason.Replaced, "Demo staff", Now.AddDays(-20), Now.AddDays(-20), Now, null, Now, false);

    public static T Presenter<T>(object state) where T : PresenterBase
    {
        T presenter = (T)RuntimeHelpers.GetUninitializedObject(typeof(T));
        typeof(T).BaseType!.GetProperty("State")!.SetValue(presenter, state);
        typeof(PresenterBase).GetField("_lifetime", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(presenter, new CancellationTokenSource());
        return presenter;
    }

    public static (Type Component, IDictionary<string, object> Parameters) Scene(string scene)
    {
        if (scene == "device") return (typeof(CaptureDeviceView), new Dictionary<string, object> { ["DeviceId"] = Id });
        if (scene == "licences") return (typeof(CaptureLicenceList), new Dictionary<string, object> { ["TenantId"] = Id, ["Seats"] = 5 });
        PlatformTenantSubscriptionDetail current = new(Id, Id, Id, "BUSINESS", "Business", 1, false, PlatformSubscriptionStatus.Active,
            PlatformSubscriptionTerm.Monthly, 5, 4, 10m, 50m, 50m, 0m, true, "USD", null, Now.AddDays(-15), Now.AddDays(15), false, Now,
            PlatformSubscriptionAccess.Full, null, [], [], 0m, 50m, false, null, null, []);
        return (typeof(TenantSubscriptionForm), new Dictionary<string, object>
        {
            ["Mode"] = TenantSubscriptionMode.Change, ["Current"] = current,
            ["Options"] = new[] { new PlatformPlanOption(Id, "BUSINESS", "Business", "USD", 10m, 100m, 0m, 1, 10, null) },
            ["Quote"] = new PlatformSubscriptionQuoteItem(PlatformSubscriptionChangeTiming.Now, "BUSINESS", PlatformSubscriptionTerm.Monthly, 7, 10m, 70m, "USD", Now, false, 70m)
        });
    }
}
