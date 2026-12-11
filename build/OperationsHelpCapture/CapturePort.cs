using System.Reflection;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CapturePort.cs
// PURPOSE:
// Refuses every application-port call in the isolated fixture.
// RESPONSIBILITIES:
// - Make accidental database or service work fail immediately.
// IMPORTANT NOTES:
// - Only constructor dependencies are supplied; no port is used.
// =========================================================
public class CapturePort : DispatchProxy
{
    public static T Refuse<T>() where T : class => Create<T, CapturePort>();

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
        throw new InvalidOperationException("Application ports are disabled in captures.");
}
