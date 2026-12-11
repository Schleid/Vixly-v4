using System.Text.RegularExpressions;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Mail;

// =========================================================
// FILE: OperationsCompanyMail.cs
//
// PURPOSE:
// The company's own mail server: its emails to its customers leave from its own address (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the sender, the reply address and the server (host, port, TLS, user name, password kept protected)
// - Testing after every change of the server; On after a test passes; Problem when the server fails, Off when turned off
// - When the server fails: since when, why, when to try again, when the administrators were last told
//
// IMPORTANT NOTES:
// - One per company (unique index); the password is never shown again
// - Staff sign-in emails and the company's own Vixly notices never use it (owner, 2026-12-03)
// - Bound to its tenant by OperationsEntity
// =========================================================
public sealed partial class OperationsCompanyMail : OperationsEntity
{
    private OperationsCompanyMail()
    {
        FromAddress = string.Empty;
        FromName = string.Empty;
        Host = string.Empty;
        UserName = string.Empty;
        PasswordProtected = string.Empty;
    }

    private OperationsCompanyMail(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        FromAddress = string.Empty;
        FromName = string.Empty;
        Host = string.Empty;
        UserName = string.Empty;
        PasswordProtected = string.Empty;
    }

    public string FromAddress { get; private set; }

    public string FromName { get; private set; }

    public string? ReplyTo { get; private set; }

    public string Host { get; private set; }

    public int Port { get; private set; }

    public bool UseTls { get; private set; }

    public string UserName { get; private set; }

    public string PasswordProtected { get; private set; }

    public OperationsCompanyMailState State { get; private set; }

    public DateTimeOffset StateUtc { get; private set; }

    public DateTimeOffset? TestedUtc { get; private set; }

    public string? ProblemReason { get; private set; }

    public DateTimeOffset? NextTryUtc { get; private set; }

    public DateTimeOffset? AlertedUtc { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    // The part after @ of the sender's address.
    public string Domain => FromAddress[(FromAddress.IndexOf('@', StringComparison.Ordinal) + 1)..];

    // Emails go through the company's server (and are held while it fails).
    public bool Sends => State is OperationsCompanyMailState.On or OperationsCompanyMailState.Problem;

    public static OperationsCompanyMail Create(Guid tenantId, string fromAddress, string? fromName, string? replyTo, string host, int port, bool useTls, string userName,
        string passwordProtected, IReadOnlyCollection<string> refusedDomains, Guid byUserId, DateTimeOffset utcNow)
    {
        OperationsCompanyMail mail = new(tenantId, utcNow);
        mail.Change(fromAddress, fromName, replyTo, host, port, useTls, userName, passwordProtected, refusedDomains, byUserId, utcNow);
        return mail;
    }

    // Any change goes back to Testing: the company's emails keep using Vixly's server until a test passes.
    public void Change(string fromAddress, string? fromName, string? replyTo, string host, int port, bool useTls, string userName, string? passwordProtected,
        IReadOnlyCollection<string> refusedDomains, Guid byUserId, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(refusedDomains);
        string address = Address(fromAddress) ?? throw new DomainException(OperationsCompanyMailErrors.AddressInvalid);
        string? reply = string.IsNullOrWhiteSpace(replyTo) ? null : Address(replyTo) ?? throw new DomainException(OperationsCompanyMailErrors.AddressInvalid);
        string domain = address[(address.IndexOf('@', StringComparison.Ordinal) + 1)..];

        if (refusedDomains.Any(refused => !string.IsNullOrWhiteSpace(refused)
            && (domain.Equals(refused.Trim(), StringComparison.OrdinalIgnoreCase) || domain.EndsWith("." + refused.Trim(), StringComparison.OrdinalIgnoreCase))))
        {
            throw new DomainException(OperationsCompanyMailErrors.DomainNotAllowed);
        }

        string server = host?.Trim().ToLowerInvariant() ?? string.Empty;
        string user = userName?.Trim() ?? string.Empty;

        if (server.Length is 0 or > OperationsCompanyMailLimits.HostMaxLength || !HostShape().IsMatch(server) || port is < 1 or > 65535
            || user.Length is 0 or > OperationsCompanyMailLimits.UserNameMaxLength || user.Any(char.IsWhiteSpace))
        {
            throw new DomainException(OperationsCompanyMailErrors.ServerInvalid);
        }

        string? password = string.IsNullOrEmpty(passwordProtected) ? (PasswordProtected.Length > 0 ? PasswordProtected : null) : passwordProtected;

        if (password is null)
        {
            throw new DomainException(OperationsCompanyMailErrors.PasswordRequired);
        }

        string name = (fromName ?? string.Empty).Trim();
        (FromAddress, FromName, ReplyTo, Host, Port, UseTls, UserName, PasswordProtected) =
            (address, name.Length > OperationsCompanyMailLimits.NameMaxLength ? name[..OperationsCompanyMailLimits.NameMaxLength] : name, reply, server, port, useTls, user, password);
        ChangedByUserId = byUserId;
        Move(OperationsCompanyMailState.Testing, utcNow);
        MarkAsModified(utcNow);
    }

    // A test email went through: the company's emails use its server from now on.
    public void TestPassed(DateTimeOffset utcNow)
    {
        if (State == OperationsCompanyMailState.Off)
        {
            throw new DomainException(OperationsCompanyMailErrors.NotSet);
        }

        TestedUtc = utcNow;
        Move(OperationsCompanyMailState.On, utcNow);
        MarkAsModified(utcNow);
    }

    public void TurnOff(Guid byUserId, DateTimeOffset utcNow)
    {
        ChangedByUserId = byUserId;
        Move(OperationsCompanyMailState.Off, utcNow);
        MarkAsModified(utcNow);
    }

    // The server refused or could not be reached: emails wait; true when this starts a problem (the administrators are told).
    public bool Failed(string reason, DateTimeOffset utcNow)
    {
        if (!Sends)
        {
            return false;
        }

        string text = string.IsNullOrWhiteSpace(reason) ? "-" : reason.Trim();
        ProblemReason = text.Length > OperationsCompanyMailLimits.ReasonMaxLength ? text[..OperationsCompanyMailLimits.ReasonMaxLength] : text;
        NextTryUtc = utcNow.Add(OperationsCompanyMailLimits.RetryEvery);
        bool started = State != OperationsCompanyMailState.Problem;

        if (started)
        {
            State = OperationsCompanyMailState.Problem;
            StateUtc = utcNow;
            AlertedUtc = null;
        }

        MarkAsModified(utcNow);
        return started;
    }

    // The server answered again: the held emails can go.
    public void Recovered(DateTimeOffset utcNow)
    {
        if (State != OperationsCompanyMailState.Problem)
        {
            return;
        }

        Move(OperationsCompanyMailState.On, utcNow);
        MarkAsModified(utcNow);
    }

    public bool AlertDue(DateTimeOffset utcNow) =>
        State == OperationsCompanyMailState.Problem && (AlertedUtc is null || AlertedUtc.Value.Add(OperationsCompanyMailLimits.AlertAgainAfter) <= utcNow);

    public void Alerted(DateTimeOffset utcNow)
    {
        AlertedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    private void Move(OperationsCompanyMailState state, DateTimeOffset utcNow)
    {
        State = state;
        StateUtc = utcNow;
        ProblemReason = null;
        NextTryUtc = null;
        AlertedUtc = null;
    }

    private static string? Address(string? value)
    {
        string text = value?.Trim() ?? string.Empty;
        return text.Length <= OperationsCompanyMailLimits.AddressMaxLength && Vixly.Shared.Kernel.ValueObjects.EmailAddress.TryCreate(text, out Vixly.Shared.Kernel.ValueObjects.EmailAddress? email)
            && email is not null ? email.Value : null;
    }

    [GeneratedRegex(@"^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?(\.[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?)*$", RegexOptions.CultureInvariant)]
    private static partial Regex HostShape();
}
