using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Vixly.Platform.Infrastructure.Mail;
using Vixly.Platform.Resources;
using Vixly.Shared.Kernel.Localization;

namespace Vixly.Platform.Infrastructure.Tests;

// =========================================================
// FILE: PlatformMailSenderTests.cs
//
// PURPOSE:
// Checks the mail sender against the pickup directory.
//
// RESPONSIBILITIES:
// - An address with non-ASCII characters (lucía@...) is
//   written, not refused
// - Every message has its own Message-ID at the sender's
//   domain and no hidden text (hosting provider, 2026-11-05:
//   mail without them was refused as spam)
//
// IMPORTANT NOTES:
// - Found in the Slice 5 run: a refused address failed the
//   outbox message on every attempt and blocked the tenant's
//   stream behind it
// =========================================================
public sealed class PlatformMailSenderTests
{
    [Fact]
    public async Task Sends_to_an_address_with_non_ascii_characters()
    {
        string folder = Path.Combine(Path.GetTempPath(), "vixly-mail-" + Guid.NewGuid().ToString("N"));

        try
        {
            PlatformMailSender sender = new(new KeyText(), Options.Create(new PlatformMailOptions
            {
                FromAddress = "billing@vixly.test",
                FromName = "Vixly",
                PickupDirectory = folder
            }));

            await sender.SendAsync("lucía@atlas-messagerie.test", "Lucía", LanguageCode.Create("es"), text => ("Factura", "Hola"), CancellationToken.None);

            string file = Assert.Single(Directory.GetFiles(folder, "*.eml"));
            Assert.Contains("lucía@atlas-messagerie.test", await File.ReadAllTextAsync(file), StringComparison.Ordinal);
        }
        finally
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }
    }

    [Fact]
    public async Task Each_message_has_its_own_message_id_and_no_hidden_text()
    {
        string folder = Path.Combine(Path.GetTempPath(), "vixly-mail-" + Guid.NewGuid().ToString("N"));

        try
        {
            PlatformMailSender sender = new(new KeyText(), Options.Create(new PlatformMailOptions
            {
                FromAddress = "noreply@vixly.test",
                FromName = "Vixly",
                PickupDirectory = folder
            }));

            await sender.SendAsync("ada@example.test", "Ada", LanguageCode.Create("en"), text => ("Set up your account", "Hello Ada,\n\nhttps://vixly.test/invitation?token=1\n\nThanks"), CancellationToken.None);
            await sender.SendAsync("ada@example.test", "Ada", LanguageCode.Create("en"), text => ("Set up your account", "Hello again"), CancellationToken.None);

            string[] files = Directory.GetFiles(folder, "*.eml");
            Assert.Equal(2, files.Length);
            string[] ids = files.Select(file => System.Text.RegularExpressions.Regex.Match(File.ReadAllText(file), @"(?im)^Message-ID: (<[0-9a-f]{32}\.\d+@vixly\.test>)\r?$").Groups[1].Value).ToArray();
            Assert.All(ids, id => Assert.NotEmpty(id));
            Assert.NotEqual(ids[0], ids[1]);

            foreach (string file in files)
            {
                string text = File.ReadAllText(file);
                Assert.Single(System.Text.RegularExpressions.Regex.Matches(text, @"(?im)^Message-ID:"));
                Assert.Contains("<table", Decoded(text), StringComparison.Ordinal);
                Assert.DoesNotContain("display:none", Decoded(text), StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("opacity:0", Decoded(text), StringComparison.OrdinalIgnoreCase);
            }
        }
        finally
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }
    }

    // The message body as written: quoted-printable and base64 parts decoded.
    private static string Decoded(string message)
    {
        string joined = message.Replace("=\r\n", string.Empty, StringComparison.Ordinal);
        string text = System.Text.RegularExpressions.Regex.Replace(joined, "=([0-9A-F]{2})", match => ((char)Convert.ToInt32(match.Groups[1].Value, 16)).ToString());
        foreach (System.Text.RegularExpressions.Match block in System.Text.RegularExpressions.Regex.Matches(message, @"Content-Transfer-Encoding: base64\r?\n\r?\n(?<data>[A-Za-z0-9+/=\r\n]+)"))
        {
            text += System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(block.Groups["data"].Value.Replace("\r", string.Empty).Replace("\n", string.Empty)));
        }

        return text;
    }

    private sealed class KeyText : IStringLocalizer<PlatformText>
    {
        public LocalizedString this[string name] => new(name, name);

        public LocalizedString this[string name, params object[] arguments] => this[name];

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => Array.Empty<LocalizedString>();
    }
}
