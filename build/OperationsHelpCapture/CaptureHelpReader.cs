using Vixly.Operations.Domain.Access;
using Vixly.Operations.Web.Features.Help;
using Vixly.Shared.Help;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureHelpReader.cs
// PURPOSE:
// Supplies fictional reader context to checklist help links.
// RESPONSIBILITIES:
// - Keep the preview independent from authentication and data.
// IMPORTANT NOTES:
// - Never registered by an application host.
// =========================================================
public sealed class CaptureHelpReader : IOperationsHelpReaderSource
{
    public Task<OperationsHelpReaderContext> GetAsync(string? route = null) => Task.FromResult(new OperationsHelpReaderContext(
        new HelpReader(OperationsPermissions.All, ["partner_agents", "text_messages", "tenant_api", "website_theme", "website_content", "training_data", "owner_or_admin"]),
        "Bluewater Shipping", "https://bluewater-shipping.example/customer"));
}
