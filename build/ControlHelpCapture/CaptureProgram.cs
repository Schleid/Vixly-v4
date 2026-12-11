using System.Globalization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.FileProviders;
using Vixly.Platform.Application.UseCases.Licensing;
using Vixly.Platform.Domain.Licensing;
using Vixly.Platform.Web.Endpoints;
using Vixly.Platform.Web.Features.Licensing;
using Vixly.Platform.Web.Security;

namespace Vixly.ControlHelpCapture;

// =========================================================
// FILE: CaptureProgram.cs
// PURPOSE:
// Serves real Control licence components with fictional data.
// RESPONSIBILITIES:
// - Expose read-only loopback pages for localized screenshots.
// IMPORTANT NOTES:
// - No database, authentication, live use cases or POST routes.
// =========================================================
public static class CaptureProgram
{
    public static async Task Main(string[] args)
    {
        string root = Directory.GetCurrentDirectory();
        WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions { ContentRootPath = root,
            WebRootPath = Path.Combine(root, "src/Platform/Vixly.Platform.Web/wwwroot") });
        builder.WebHost.UseUrls("http://127.0.0.1:7446");
        builder.Services.AddRazorComponents();
        builder.Services.AddLocalization();
        if (args.Contains("--export")) builder.Services.AddScoped<Microsoft.AspNetCore.Components.NavigationManager, CaptureNavigation>();
        builder.Services.AddScoped<PlatformInteractiveRequest>();
        builder.Services.AddScoped<PlatformErrorText>();
        builder.Services.AddScoped(_ => CaptureData.Presenter<DevicePresenter>(new DeviceState(
            new PlatformDeviceDetail(CaptureData.Device(PlatformDeviceStatus.ReleasePending), [], new(true, true)), true, null, null, null)));
        builder.Services.AddScoped(_ => CaptureData.Presenter<TenantLicenceListPresenter>(new TenantLicenceListState(
            [CaptureData.Device(PlatformDeviceStatus.Active), CaptureData.Device(PlatformDeviceStatus.ReleasePending) with { DeviceId = Guid.NewGuid(), Number = "D-DEMO-002", Name = "Retired receiving PC" }], true, null)));
        WebApplication app = builder.Build();
        if (args.Contains("--export"))
        {
            await CaptureExport.WriteAsync(root, app.Services);
            return;
        }
        app.UseStaticFiles();
        app.UseStaticFiles(new StaticFileOptions { RequestPath = "/_content/Vixly.Shared.UI", FileProvider = new PhysicalFileProvider(Path.Combine(root, "src/Shared/Vixly.Shared.UI/wwwroot")) });
        app.MapGet("/capture/{language}/{scene}", (string language, string scene) =>
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(language);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
            var sample = CaptureData.Scene(scene);
            return new RazorComponentResult<CapturePage>(new { Component = sample.Component, Parameters = sample.Parameters });
        });
        await app.RunAsync();
    }
}
