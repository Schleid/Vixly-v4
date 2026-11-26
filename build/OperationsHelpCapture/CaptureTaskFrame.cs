using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureTaskFrame.cs
// PURPOSE:
// Frames real form fragments for page-only annotated captures.
// RESPONSIBILITIES:
// - Supply a title and the original component parameters.
// IMPORTANT NOTES:
// - Form controls remain the unmodified application components.
// =========================================================
public sealed class CaptureTaskFrame : ComponentBase
{
    [Parameter] public Type Component { get; set; } = null!;
    [Parameter] public Dictionary<string, object?> Parameters { get; set; } = [];
    [Parameter] public string Title { get; set; } = "";

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<CaptureEditorShell>(0);
        builder.AddAttribute(1, "Title", Title);
        builder.AddAttribute(2, "ChildContent", (RenderFragment)(content =>
        {
            content.OpenComponent(0, Component);
            content.AddMultipleAttributes(1, Parameters!);
            content.CloseComponent();
        }));
        builder.CloseComponent();
    }
}
