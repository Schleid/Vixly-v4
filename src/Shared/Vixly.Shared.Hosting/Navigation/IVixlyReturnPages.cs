namespace Vixly.Shared.Hosting.Navigation;

// =========================================================
// FILE: IVixlyReturnPages.cs
//
// PURPOSE:
// What each application tells the back links: its own paths and the names of its pages, in the reader's language.
//
// RESPONSIBILITIES:
// - Name the page at a path (its menu name), or none
// - Give the back link's text: "Back to {page}", or "Back" for a page without a name
//
// IMPORTANT NOTES:
// - Implemented once per application (Control, the staff workspace, the customer portal)
// =========================================================
public interface IVixlyReturnPages
{
    // The application's own paths: "/" for all, "/staff", "/customer".
    string Prefix { get; }

    string? PageName(string path);

    string BackTo(string page);

    string Back { get; }
}
