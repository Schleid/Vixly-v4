using System.Security.Cryptography;
using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Tickets;
using Vixly.Operations.Domain.Exports;
using Vixly.Operations.Domain.Identity;
using Vixly.Shared.Kernel.Localization;

namespace Vixly.Operations.Application.Exports;

// =========================================================
// FILE: OperationsDataExports.cs
//
// PURPOSE:
// Prepares the company's data exports in the background (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Delete the files whose 7 days are over
// - Build the waiting export, keep it, and email the Owner: started, then ready or failed
// - For an account that ended (Control): make a download link and email it to the Owner on file
//
// IMPORTANT NOTES:
// - One company at a time, one export at a time; run by OperationsDataExportWorker
// - An export left building for an hour (the site stopped) is marked failed and can be asked again
// =========================================================
public sealed class OperationsDataExports
{
    private static readonly TimeSpan Stuck = TimeSpan.FromHours(1);

    private readonly IOperationsDataExportRepository _exports;

    private readonly IOperationsDataExportWriter _writer;

    private readonly IOperationsFileStore _files;

    private readonly IOperationsUserRepository _users;

    private readonly OperationsTicketPeople _people;

    private readonly IOperationsBrandRepository _brands;

    private readonly IOperationsIdentityMailer _mailer;

    private readonly IOperationsPortalLinks _links;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly Vixly.Operations.Application.Messaging.OperationsOutboxWriter _outbox;

    public OperationsDataExports(IOperationsDataExportRepository exports, IOperationsDataExportWriter writer, IOperationsFileStore files, IOperationsUserRepository users,
        OperationsTicketPeople people, IOperationsBrandRepository brands, IOperationsIdentityMailer mailer, IOperationsPortalLinks links, OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork, Vixly.Operations.Application.Messaging.OperationsOutboxWriter outbox)
    {
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _people = people ?? throw new ArgumentNullException(nameof(people));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _mailer = mailer ?? throw new ArgumentNullException(nameof(mailer));
        _links = links ?? throw new ArgumentNullException(nameof(links));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<int> RunAsync(Guid tenantId, string slug, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        int done = 0;

        foreach (OperationsDataExport expired in await _exports.ListExpiredAsync(utcNow, cancellationToken))
        {
            if (expired.Expire(utcNow) is { } file)
            {
                await _files.DeleteAsync(tenantId, file, cancellationToken);
            }

            done++;
        }

        if (done > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        IReadOnlyList<OperationsDataExport> open = await _exports.ListOpenAsync(cancellationToken);

        foreach (OperationsDataExport stuck in open.Where(item => item.Status == OperationsDataExportStatus.Building && item.StartedUtc < utcNow - Stuck))
        {
            stuck.Fail("ops.exports.interrupted", utcNow);
            ReportFailure(tenantId, stuck);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        if (open.FirstOrDefault(item => item.Status == OperationsDataExportStatus.Waiting) is not { } export)
        {
            return done;
        }

        string company = await _brands.FindDisplayNameAsync(cancellationToken) ?? slug;
        (string address, string name, LanguageCode language) = await RecipientAsync(export, cancellationToken);
        string page = _links.Page(slug, "/staff/company/export");
        export.Start(utcNow);
        _audit.Record(export.RequestedByUserId, "ops.exports.started", nameof(OperationsDataExport), export.Id, after: new { control = export.PlatformRequestId is not null });
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (export.RequestedByUserId is not null)
        {
            await _mailer.SendDataExportAsync(new OperationsDataExportMail("started", address, name, language, company, page, string.Empty), cancellationToken);
        }

        try
        {
            OperationsDataExportFile file = await _writer.WriteAsync(tenantId, language.Value, company, utcNow, cancellationToken);
            string key = await _files.SaveAsync(tenantId, "exports", file.Zip, "application/zip", cancellationToken);
            export.Finish(key, file.Zip.LongLength, file.Tables, file.Rows, utcNow);
            _audit.Record(null, "ops.exports.ready", nameof(OperationsDataExport), export.Id, after: new { tables = file.Tables, rows = file.Rows, size = file.Zip.LongLength });
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            export.Fail(OperationsDataExportErrors.Failed.Code, utcNow);
            ReportFailure(tenantId, export);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // The Owner of a closed account cannot ask again from the page; Control is told instead.
            if (export.PlatformRequestId is null)
            {
                await _mailer.SendDataExportAsync(new OperationsDataExportMail("failed", address, name, language, company, page, string.Empty), cancellationToken);
            }

            throw;
        }

        string expires = export.ExpiresUtc!.Value.ToString("yyyy-MM-dd HH:mm 'UTC'", System.Globalization.CultureInfo.InvariantCulture);

        if (export.PlatformRequestId is null)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _mailer.SendDataExportAsync(new OperationsDataExportMail("ready", address, name, language, company, page, expires), cancellationToken);
            return done + 1;
        }

        // The account ended: a link that works without signing in, for 7 days; only its hash is kept.
        // The link starts with the company's id, so it is looked up within that company only.
        string token = tenantId.ToString("N") + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        export.Link(Hash(token), utcNow);
        _outbox.Write(OperationsDataExportMessages.Report, tenantId, export.PlatformRequestId.Value,
            new OperationsDataExportReport(export.PlatformRequestId.Value, OperationsDataExportReport.Ready, address, export.ExpiresUtc, null));
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _mailer.SendDataExportAsync(new OperationsDataExportMail("link", address, name, language, company, _links.Page(slug, LinkPath + token), expires), cancellationToken);
        return done + 1;
    }

    public const string LinkPath = "/data-export/";

    public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token ?? string.Empty)));

    // The company a link belongs to: its first 32 characters; null when the link is not one of ours.
    public static Guid? TenantOf(string? token) =>
        token is { Length: 96 } && token.All(char.IsAsciiHexDigitLower) && Guid.TryParseExact(token[..32], "N", out Guid tenantId) && tenantId != Guid.Empty ? tenantId : null;

    private void ReportFailure(Guid tenantId, OperationsDataExport export)
    {
        if (export.PlatformRequestId is { } requestId)
        {
            _outbox.Write(OperationsDataExportMessages.Report, tenantId, requestId,
                new OperationsDataExportReport(requestId, OperationsDataExportReport.Failed, null, null, export.FailureCode));
        }
    }

    private async Task<(string Address, string Name, LanguageCode Language)> RecipientAsync(OperationsDataExport export, CancellationToken cancellationToken)
    {
        OperationsUser? owner = export.RequestedByUserId is { } userId
            ? await _users.GetAsync(userId, cancellationToken)
            : (await _people.OwnersAsync(cancellationToken)).FirstOrDefault();

        string address = export.RecipientEmail ?? owner?.Email.Value ?? string.Empty;
        return (address, owner?.FullName ?? address, owner?.PreferredLanguage ?? LanguageCode.Create("en"));
    }
}
