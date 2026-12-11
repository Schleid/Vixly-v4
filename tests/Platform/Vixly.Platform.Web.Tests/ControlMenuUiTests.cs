using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Web.Features.Navigation;

namespace Vixly.Platform.Web.Tests;

// =========================================================
// FILE: ControlMenuUiTests.cs
//
// PURPOSE:
// Proves Control shows menu items, groups and home buttons only to people whose rights open their page (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Nobody's rights: only home, help and my account
// - One right: its pages show, a group with none hides; SuperUser sees everything
// - The home buttons follow the same rules; the invite button says what it does
//
// IMPORTANT NOTES:
// - The rights are handed in directly; loading them is the help pages' use case, tested with them
// =========================================================
public sealed class ControlMenuUiTests : BunitContext
{
    private void Prepare(ControlMenuAccess access)
    {
        Services.AddLocalization();
        AddAuthorization().SetAuthorized("Ada Lovelace");
        ComponentFactories.AddStub<Vixly.Platform.Web.Features.Help.PlatformHelpContextLink>();
        ComponentFactories.AddStub<NavCount>();
        ComponentFactories.AddStub<Vixly.Platform.Web.Features.Dashboard.ControlOverview>();
        ComponentFactories.AddStub<ControlMenu>(parameters => builder =>
        {
            builder.OpenComponent<CascadingValue<ControlMenuAccess>>(0);
            builder.AddAttribute(1, "Value", access);
            builder.AddAttribute(2, "ChildContent", parameters.Get(p => p.ChildContent));
            builder.CloseComponent();
        });
    }

    private static ControlMenuAccess Holding(params string[] codes) => new(codes.ToHashSet(StringComparer.Ordinal), false);

    private static List<string> Links(IRenderedComponent<Vixly.Platform.Web.Components.Layout.MainLayout> view) =>
        view.FindAll(".vx-sidebar__nav a").Select(link => link.GetAttribute("href") ?? "").ToList();

    [Fact]
    public void WithoutRights_OnlyHomeHelpAndMyAccountShow_AndTheNameOpensMyAccount()
    {
        Prepare(ControlMenuAccess.Nobody);
        var view = Render<Vixly.Platform.Web.Components.Layout.MainLayout>();

        Assert.Equal(new[] { "/", "/account" }, Links(view));
        // Owner, 2026-11-10: Help sits below the menu, just above the name card, for everyone.
        Assert.Equal("/help", view.Find(".vx-sidebar__help a").GetAttribute("href"));
        Assert.Empty(view.FindAll(".vx-sidebar__nav a[href='/help']"));
        Assert.Empty(view.FindAll("[data-nav-group=organizations], [data-nav-group=commercial], [data-nav-group=security]"));
        Assert.Equal("/account", view.Find("a.vx-user-card__name").GetAttribute("href"));
    }

    [Fact]
    public void OneRight_ShowsItsPagesOnly_AndSuperUserSeesEverything()
    {
        Prepare(Holding(PlatformPermissions.BillingView));
        var view = Render<Vixly.Platform.Web.Components.Layout.MainLayout>();
        List<string> links = Links(view);

        Assert.Contains("/invoices", links);
        Assert.Contains("/payments/zelle", links);
        Assert.Contains("/billing/settings", links);
        Assert.DoesNotContain("/users", links);
        Assert.DoesNotContain("/tenants", links);
        Assert.DoesNotContain("/leads", links);
        Assert.Empty(view.FindAll("[data-nav-group=security], [data-nav-group=organizations]"));

        Assert.True(new ControlMenuAccess(new HashSet<string>(), true).ShowsAny(ControlMenuRights.Pages.Keys));
    }

    // Owner, 2026-12-03: the Legal role sees the legal and compliance chapter and nothing else.
    [Fact]
    public void LegalRole_SeesTheLegalChapterOnly()
    {
        Prepare(Holding(Vixly.Platform.Application.Security.PlatformSystemRoles.Definitions[Vixly.Platform.Application.Security.PlatformSystemRoles.Legal].ToArray()));
        var view = Render<Vixly.Platform.Web.Components.Layout.MainLayout>();

        Assert.Equal(new[] { "/", "/legal", "/legal/acceptances", "/legal/emails", "/legal/providers", "/legal/requests", "/legal/incidents", "/legal/settings", "/account" }, Links(view));
        Assert.Single(view.FindAll("[data-nav-group=legal]"));
    }

    [Fact]
    public void LegalViewAlone_DoesNotShowTheEmailCatalogue()
    {
        Prepare(Holding(PlatformPermissions.LegalView));
        var view = Render<Vixly.Platform.Web.Components.Layout.MainLayout>();

        Assert.Contains("/legal/acceptances", Links(view));
        Assert.DoesNotContain("/legal/emails", Links(view));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TrialEmails_AreASetting_ShownOnlyToThoseWhoConfigureUsage(bool configure)
    {
        // Owner, 2026-12-10: moved from the Usage page to Settings.
        Prepare(configure ? Holding(PlatformPermissions.UsageView, PlatformPermissions.UsageConfigure) : Holding(PlatformPermissions.UsageView));
        var view = Render<Vixly.Platform.Web.Components.Layout.MainLayout>();

        Assert.Equal(configure, Links(view).Contains("/usage/settings"));
        Assert.Equal(configure ? 1 : 0, view.FindAll("[data-nav-group=system] a[href='/usage/settings']").Count);
    }

    [Fact]
    public void EveryMenuAddress_HasItsRight()
    {
        Prepare(new ControlMenuAccess(new HashSet<string>(), true));
        var view = Render<Vixly.Platform.Web.Components.Layout.MainLayout>();

        foreach (string link in Links(view).Where(link => link is not "/" and not "/help" and not "/account"))
        {
            Assert.True(ControlMenuRights.Pages.ContainsKey(link), link);
        }
    }

    [Fact]
    public void HomeButtons_FollowTheRights_AndTheInviteButtonSaysInvite()
    {
        Prepare(Holding(PlatformPermissions.OffersManage, PlatformPermissions.AuditView));
        var view = Render<Vixly.Platform.Web.Components.Pages.Home>();

        Assert.Single(view.FindAll("a[href='/offers/new']"));
        Assert.Empty(view.FindAll("a[href='/users/invite']"));
        Assert.Equal(new[] { "/audit" }, view.FindAll(".vx-control-shortcuts a").Select(link => link.GetAttribute("href")).ToArray());

        ComponentFactories.AddStub<ControlMenu>(parameters => builder =>
        {
            builder.OpenComponent<CascadingValue<ControlMenuAccess>>(0);
            builder.AddAttribute(1, "Value", Holding(PlatformPermissions.UsersCreate));
            builder.AddAttribute(2, "ChildContent", parameters.Get(p => p.ChildContent));
            builder.CloseComponent();
        });
        var invite = Render<Vixly.Platform.Web.Components.Pages.Home>();
        Assert.Equal("Invite a user", invite.Find("a[href='/users/invite']").TextContent.Trim());
        Assert.Empty(invite.FindAll("a[href='/offers/new']"));
    }
}
