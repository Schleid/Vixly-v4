using System.Text.Json;
using Vixly.PrintHelper.Core;

namespace Vixly.DriverApp;

// =========================================================
// FILE: SecureSettingsStore.cs
//
// PURPOSE:
// Keeps the driver app's settings in the phone's secure storage (driver and customer apps design 2026-12-10, section 13.2).
//
// RESPONSIBILITIES:
// - Load and save the company's address, the phone's print key and the printer, as JSON in SecureStorage (Keychain, Keystore)
//
// IMPORTANT NOTES:
// - The print key never leaves secure storage; the staff sign-in is the web view's own cookie
// =========================================================
public sealed class SecureSettingsStore : ISettingsStore
{
    private const string Key = "driver-app-settings";

    public async Task<PrintHelperSettings> LoadAsync()
    {
        try
        {
            string? json = await SecureStorage.Default.GetAsync(Key);
            return json is null ? PrintHelperSettings.Empty : JsonSerializer.Deserialize<PrintHelperSettings>(json) ?? PrintHelperSettings.Empty;
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            return PrintHelperSettings.Empty;
        }
    }

    public Task SaveAsync(PrintHelperSettings settings) => SecureStorage.Default.SetAsync(Key, JsonSerializer.Serialize(settings));
}
