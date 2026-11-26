using Microsoft.AspNetCore.Components.Rendering;
using Vixly.Operations.Web.Components.Editor;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureEditorShell.cs
// PURPOSE:
// Hosts real task markup without staff identity or database menus.
// RESPONSIBILITIES:
// - Render the actual page body with original Operations styles.
// IMPORTANT NOTES:
// - No real account, tenant, customer, operational record or API.
// =========================================================
public sealed class CaptureEditorShell : EditorShell
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.AddMarkupContent(0, "<!DOCTYPE html><html lang=\"" + System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            + "\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">"
            + "<link rel=\"stylesheet\" href=\"/_content/Vixly.Shared.UI/vixly-theme.css\">"
            + "<link rel=\"stylesheet\" href=\"/_content/Vixly.Shared.UI/vixly-primitives.css\">"
            + "<link rel=\"stylesheet\" href=\"/css/ops-editor.css\"><link rel=\"stylesheet\" href=\"/css/ops-help.css\">"
            + "<link rel=\"stylesheet\" href=\"/css/ops-experience.css\"><link rel=\"stylesheet\" href=\"/css/ops-inspection.css\">"
            + "<link rel=\"stylesheet\" href=\"/css/ops-continuity.css\">"
            + "<link rel=\"stylesheet\" href=\"/css/ops-counter.css\"></head><body class=\"ops-editor\">");
        builder.OpenElement(1, "main");
        builder.AddAttribute(2, "id", "main-content");
        builder.AddAttribute(3, "style", "padding:32px;max-width:1200px;margin:auto");
        builder.OpenElement(4, "h1");
        builder.AddContent(5, Title);
        builder.CloseElement();
        builder.AddContent(6, ChildContent);
        builder.CloseElement();
        builder.AddMarkupContent(7, "<script src=\"/_content/Vixly.Shared.UI/vixly-forms.js\" defer></script>"
            + "<script src=\"/js/ops-tabs.js\" defer></script><script src=\"/js/ops-counter-side.js\" defer></script>"
            + "<script src=\"/js/ops-cashier-tenders.js\" defer></script></body></html>");
    }
}
