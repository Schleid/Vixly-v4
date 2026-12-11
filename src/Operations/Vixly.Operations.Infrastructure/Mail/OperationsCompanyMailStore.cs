using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Mail;
using Vixly.Operations.Infrastructure.Persistence;

namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsCompanyMailStore.cs
//
// PURPOSE:
// The company's own mail server for the sender: read it, make its SMTP client, hold an email it cannot take (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Read the settings of the company in scope (no tracking)
// - Make the client with the password read back from its protection
// - Hold an email in its own scope and unit of work; when the server just failed, mark it failing at the same time
//
// IMPORTANT NOTES:
// - A held email is saved on its own, never with or against the caller's work (like the text log)
// - In development (a pickup folder), the company's emails are written there too, from its address
// - Never logs addresses, bodies or the password
// =========================================================
public sealed class OperationsCompanyMailStore
{
    private readonly IOperationsTenantScope _scope;

    private readonly OperationsDbContext _db;

    private readonly IServiceScopeFactory _scopes;

    private readonly IOperationsSecretProtector _protector;

    private readonly TimeProvider _timeProvider;

    private readonly ILogger<OperationsCompanyMailStore> _logger;

    public OperationsCompanyMailStore(IOperationsTenantScope scope, OperationsDbContext db, IServiceScopeFactory scopes, IOperationsSecretProtector protector, TimeProvider timeProvider,
        ILogger<OperationsCompanyMailStore> logger)
    {
        _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
        _protector = protector ?? throw new ArgumentNullException(nameof(protector));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<OperationsCompanyMail?> FindAsync(CancellationToken cancellationToken)
    {
        if (_scope.TenantId is not Guid tenantId)
        {
            return null;
        }

        try
        {
            return await _db.CompanyMails.AsNoTracking().FirstOrDefaultAsync(item => item.TenantId == tenantId, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The settings cannot be read: the email goes through Vixly's server, as before this feature.
            _logger.LogWarning(exception, "The company's mail settings could not be read.");
            return null;
        }
    }

    public SmtpClient CreateClient(OperationsCompanyMail server, string? pickupDirectory)
    {
        ArgumentNullException.ThrowIfNull(server);

        if (!string.IsNullOrWhiteSpace(pickupDirectory))
        {
            Directory.CreateDirectory(pickupDirectory);
            return new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                PickupDirectoryLocation = Path.GetFullPath(pickupDirectory),
                DeliveryFormat = SmtpDeliveryFormat.International
            };
        }

        string password = Password(server) ?? throw new InvalidOperationException("The company's mail password cannot be read.");
        return new SmtpClient(server.Host, server.Port)
        {
            EnableSsl = server.UseTls,
            DeliveryFormat = SmtpDeliveryFormat.International,
            Credentials = new NetworkCredential(server.UserName, password),
            Timeout = 30_000
        };
    }

    public string? Password(OperationsCompanyMail server) =>
        _protector.Unprotect((server ?? throw new ArgumentNullException(nameof(server))).PasswordProtected,
            OperationsSecretPurposes.ForTenant(OperationsSecretPurposes.MailPassword, server.TenantId));

    // Keeps the email to send later; with a reason, the server just failed: it is marked failing (the worker tells the administrators).
    public async Task HoldAsync(Guid tenantId, OperationsMailParts parts, TimeSpan keptFor, string? failure, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parts);
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenantId);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        context.HeldEmails.Add(OperationsHeldEmail.Hold(tenantId, parts.Kind, parts.ToAddress, parts.ToName, parts.FromName, parts.Language, parts.Subject, parts.Body, parts.Button,
            parts.Footer, parts.ReplyTo, parts.Attachment, keptFor, utcNow));

        if (failure is not null && await context.CompanyMails.FirstOrDefaultAsync(item => item.TenantId == tenantId, cancellationToken) is { } settings)
        {
            settings.Failed(failure, utcNow);
        }

        // The email is held even when the caller's request is being cancelled.
        await context.SaveChangesAsync(CancellationToken.None);
    }

    // The server could not take any email (unreachable, sign-in refused, sender refused); a refused recipient is not the server's fault.
    public static bool IsServerFailure(Exception exception) => exception switch
    {
        SmtpFailedRecipientException => false,
        SmtpException => true,
        IOException => true,
        System.Net.Sockets.SocketException => true,
        System.Security.Authentication.AuthenticationException => true,
        InvalidOperationException => true,
        _ => false
    };

    // The server's own words, without anything that could hold the password.
    public static string Reason(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        string text = exception is SmtpException smtp ? smtp.StatusCode + ": " + smtp.Message : exception.GetType().Name + ": " + exception.Message;
        Exception? inner = exception.InnerException;

        if (inner is not null)
        {
            text += " (" + inner.Message + ")";
        }

        return text.Length > OperationsCompanyMailLimits.ReasonMaxLength ? text[..OperationsCompanyMailLimits.ReasonMaxLength] : text;
    }
}
