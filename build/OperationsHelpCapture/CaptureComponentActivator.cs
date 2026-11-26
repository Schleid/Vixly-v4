using Microsoft.AspNetCore.Components;
using Vixly.Operations.Web.Components.Editor;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureComponentActivator.cs
// PURPOSE:
// Replaces only the database-backed workspace shell in captures.
// RESPONSIBILITIES:
// - Keep actual task components and controls unchanged.
// IMPORTANT NOTES:
// - This activator is never registered in Operations.Web.
// =========================================================
public sealed class CaptureComponentActivator : IComponentActivator
{
    public IComponent CreateInstance(Type componentType) => componentType == typeof(EditorShell)
        ? new CaptureEditorShell() : (IComponent)(Activator.CreateInstance(componentType)
            ?? throw new InvalidOperationException("Cannot create capture component."));
}
