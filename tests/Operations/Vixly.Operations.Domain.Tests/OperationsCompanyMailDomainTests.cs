using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsCompanyMailDomainTests.cs
//
// PURPOSE:
// Proves the rules of the company's own mail server and its held emails (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Own domain only, a valid server, a password; every change back to Testing
// - On after a test; Problem once (one alert, then daily); back On; a held email kept at most 7 days
//
// IMPORTANT NOTES:
// - Tests only
// =========================================================
public sealed class OperationsCompanyMailDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly string[] Refused = { "vixly.ltd" };

    [Fact]
    public void Settings_OwnDomainOnly_AndEveryChangeIsTestedAgain()
    {
        Guid tenant = Guid.NewGuid();
        Assert.Equal(OperationsCompanyMailErrors.DomainNotAllowed, Assert.Throws<DomainException>(() =>
            OperationsCompanyMail.Create(tenant, "notices@vixly.ltd", null, null, "mail.x.test", 587, true, "u", "p", Refused, Guid.NewGuid(), Now)).Error);
        Assert.Equal(OperationsCompanyMailErrors.DomainNotAllowed, Assert.Throws<DomainException>(() =>
            OperationsCompanyMail.Create(tenant, "notices@mail.vixly.ltd", null, null, "mail.x.test", 587, true, "u", "p", Refused, Guid.NewGuid(), Now)).Error);
        Assert.Equal(OperationsCompanyMailErrors.AddressInvalid, Assert.Throws<DomainException>(() =>
            OperationsCompanyMail.Create(tenant, "not an address", null, null, "mail.x.test", 587, true, "u", "p", Refused, Guid.NewGuid(), Now)).Error);
        Assert.Equal(OperationsCompanyMailErrors.ServerInvalid, Assert.Throws<DomainException>(() =>
            OperationsCompanyMail.Create(tenant, "a@x.test", null, null, "mail x.test", 587, true, "u", "p", Refused, Guid.NewGuid(), Now)).Error);
        Assert.Equal(OperationsCompanyMailErrors.ServerInvalid, Assert.Throws<DomainException>(() =>
            OperationsCompanyMail.Create(tenant, "a@x.test", null, null, "mail.x.test", 0, true, "u", "p", Refused, Guid.NewGuid(), Now)).Error);
        Assert.Equal(OperationsCompanyMailErrors.PasswordRequired, Assert.Throws<DomainException>(() =>
            OperationsCompanyMail.Create(tenant, "a@x.test", null, null, "mail.x.test", 587, true, "u", "", Refused, Guid.NewGuid(), Now)).Error);

        OperationsCompanyMail mail = OperationsCompanyMail.Create(tenant, " Notices@X.Test ", " X Co ", null, "MAIL.X.TEST", 587, true, "u", "protected", Refused, Guid.NewGuid(), Now);
        Assert.Equal((OperationsCompanyMailState.Testing, "mail.x.test", "X Co", false), (mail.State, mail.Host, mail.FromName, mail.Sends));
        mail.TestPassed(Now);
        Assert.True(mail.Sends);

        // A new server keeps the saved password and goes back to Testing.
        mail.Change("a@x.test", null, "help@x.test", "smtp.x.test", 25, false, "u2", null, Refused, Guid.NewGuid(), Now);
        Assert.Equal((OperationsCompanyMailState.Testing, "protected", "help@x.test"), (mail.State, mail.PasswordProtected, mail.ReplyTo));
        mail.TurnOff(Guid.NewGuid(), Now);
        Assert.Equal(OperationsCompanyMailErrors.NotSet, Assert.Throws<DomainException>(() => mail.TestPassed(Now)).Error);
    }

    [Fact]
    public void Failing_StartsOnce_AlertsDaily_AndRecovers()
    {
        OperationsCompanyMail mail = OperationsCompanyMail.Create(Guid.NewGuid(), "a@x.test", null, null, "mail.x.test", 587, true, "u", "p", Refused, Guid.NewGuid(), Now);
        Assert.False(mail.Failed("down", Now));
        mail.TestPassed(Now);
        Assert.True(mail.Failed("down", Now));
        Assert.False(mail.Failed("still down", Now.AddMinutes(15)));
        Assert.Equal((OperationsCompanyMailState.Problem, "still down", Now.AddMinutes(30)), (mail.State, mail.ProblemReason, mail.NextTryUtc));
        Assert.True(mail.AlertDue(Now));
        mail.Alerted(Now);
        Assert.False(mail.AlertDue(Now.AddHours(23)));
        Assert.True(mail.AlertDue(Now.AddDays(1)));
        mail.Recovered(Now.AddHours(2));
        Assert.Equal((OperationsCompanyMailState.On, null, (DateTimeOffset?)null), (mail.State, mail.ProblemReason, mail.NextTryUtc));
    }

    [Fact]
    public void HeldEmail_KeptAtMostSevenDays_ThenDropped()
    {
        OperationsHeldEmail held = OperationsHeldEmail.Hold(Guid.NewGuid(), "password_reset", "a@x.test", "A", "X", "en", "Reset", "Body", "Choose", new[] { "One", "Two" }, null, null,
            TimeSpan.FromDays(30), Now);
        Assert.Equal(Now.AddDays(7), held.ExpiresUtc);
        Assert.Equal(new[] { "One", "Two" }, held.FooterLines);
        Assert.False(held.Expired(Now.AddDays(6)));
        Assert.True(held.Expired(Now.AddDays(7)));
        held.Drop(Now.AddDays(7));
        Assert.Equal((OperationsHeldEmailStatus.Dropped, string.Empty), (held.Status, held.Body));
    }
}
