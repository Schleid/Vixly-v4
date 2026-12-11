using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Vixly.Platform.Web.Navigation;
using Vixly.Shared.Hosting.Navigation;

namespace Vixly.Platform.Web.Tests;

// =========================================================
// FILE: ControlReturnUiTests.cs
//
// PURPOSE:
// Proves that back links return to the page they were opened from (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - From Subscriptions, the tenant page's back link returns to Subscriptions with its filters, named in the link
// - Without an origin, or with an unsafe one, the usual parent page
// - Only addresses inside the application are accepted; the redirect keeps the origin only when safe
// - Every menu page has a name for the back links
//
// IMPORTANT NOTES:
// - No database; the page's content is a stub
// =========================================================
public sealed class ControlReturnUiTests : BunitContext
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private IRenderedComponent<Vixly.Platform.Web.Components.Pages.TenantPage> Open(string address)
    {
        Services.AddLocalization();
        Services.AddScoped<IVixlyReturnPages, PlatformReturnPages>();
        Services.AddScoped<VixlyReturn>();
        ComponentFactories.AddStub<Vixly.Platform.Web.Features.Tenants.TenantSummary>();
        Services.GetRequiredService<NavigationManager>().NavigateTo(address);
        return Render<Vixly.Platform.Web.Components.Pages.TenantPage>(parameters => parameters.Add(page => page.TenantId, Tenant));
    }

    [Fact]
    public void FromSubscriptions_BackReturnsThere_WithItsFilters()
    {
        var view = Open("/tenants/" + Tenant + "?from=" + Uri.EscapeDataString("/subscriptions?status=past_due&page=2"));
        var back = view.Find("p > a");

        Assert.Equal("/subscriptions?status=past_due&page=2", back.GetAttribute("href"));
        Assert.Equal("Back to Subscriptions", back.TextContent);
    }

    [Fact]
    public void FromAPageWithoutAName_SaysBack()
    {
        var view = Open("/tenants/" + Tenant + "?from=" + Uri.EscapeDataString("/invoices/" + Guid.NewGuid()));

        Assert.Equal("Back", view.Find("p > a").TextContent);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("https://evil.example/")]
    [InlineData("//evil.example/x")]
    [InlineData("/\\evil.example")]
    [InlineData("javascript:alert(1)")]
    [InlineData("/tenants/../evil")]
    public void WithoutASafeOrigin_TheUsualParent(string? from)
    {
        var view = Open("/tenants/" + Tenant + (from is null ? string.Empty : "?from=" + Uri.EscapeDataString(from)));
        var back = view.Find("p > a");

        Assert.Equal("/tenants", back.GetAttribute("href"));
        Assert.Equal("Back to tenants", back.TextContent);
    }

    [Theory]
    [InlineData("/subscriptions?status=past_due", "/", true)]
    [InlineData("/staff/customers?q=ann", "/staff", true)]
    [InlineData("/staffing", "/staff", false)]
    [InlineData("/customer/packages", "/staff", false)]
    [InlineData("//evil.example", "/", false)]
    [InlineData("/\\evil.example", "/", false)]
    [InlineData("http://evil.example", "/", false)]
    [InlineData("/a\\b", "/", false)]
    [InlineData("/a#b", "/", false)]
    [InlineData("/a/%2e%2e/b", "/", false)]
    [InlineData("/a\nb", "/", false)]
    [InlineData("", "/", false)]
    public void OnlyAddressesInsideTheApplication_AreKept(string value, string prefix, bool kept)
    {
        Assert.Equal(kept ? value : null, VixlyReturnAddress.Safe(value, prefix));
        Assert.Null(VixlyReturnAddress.Safe("/" + new string('a', VixlyReturnAddress.MaxLength), "/"));
    }

    [Fact]
    public void TheOrigin_IsAddedOnce_BeforeTheFragment()
    {
        Assert.Equal("/tenants/1?tab=x&from=%2Fsubscriptions%3Fpage%3D2#billing", VixlyReturnAddress.With("/tenants/1?tab=x#billing", "/subscriptions?page=2"));
        Assert.Equal("/tenants/1?from=%2Fa", VixlyReturnAddress.With("/tenants/1?from=%2Fa", "/b"));
    }

    [Fact]
    public void EveryMenuPage_HasAName()
    {
        string menu = File.ReadAllText(Path.Combine(Root(), "src/Platform/Vixly.Platform.Web/Components/Layout/ControlSidebarNav.razor"));

        foreach (System.Text.RegularExpressions.Match link in System.Text.RegularExpressions.Regex.Matches(menu, "<NavLink href=\"(?<href>[^\"]+)\""))
        {
            Assert.True(PlatformReturnPages.Pages.ContainsKey(link.Groups["href"].Value), link.Groups["href"].Value);
        }
    }

    private static string Root()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "AGENTS.md"))) directory = directory.Parent;
        return directory!.FullName;
    }
}
