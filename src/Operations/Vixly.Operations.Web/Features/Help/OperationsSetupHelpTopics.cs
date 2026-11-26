namespace Vixly.Operations.Web.Features.Help;

// =========================================================
// FILE: OperationsSetupHelpTopics.cs
//
// PURPOSE:
// Maps checklist tasks to the published Operations guides.
//
// RESPONSIBILITIES:
// - Include website and staff guidance as their chapters publish.
//
// IMPORTANT NOTES:
// - Reader visibility is checked by OperationsHelpArticleLink.
// =========================================================
public static class OperationsSetupHelpTopics
{
    public static string ForChecklist(string code) => code switch
    {
        "settings" => "company-settings",
        "branch" or "receiving_warehouse" => "branches-and-warehouses",
        "services" => "shipping-services",
        "site" => "company-website",
        "staff" => "invite-staff",
        _ => string.Empty
    };
}
