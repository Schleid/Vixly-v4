using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Legal;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsDataRequestDomainTests.cs
//
// PURPOSE:
// Proves the rules of a person's data request, the anonymisation and the legal settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - A request gets its deadline and moves through its steps; lines need text
// - Anonymising replaces the person's details, keeps the code, closes the account, and happens once
// - A new company asks for a privacy notice before sign-up; the answer period stays within its bounds
//
// IMPORTANT NOTES:
// - Tests assert codes, never text (L-1)
// =========================================================
public sealed class OperationsDataRequestDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Today = new(2026, 12, 3);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static string Code(Action action) => Assert.Throws<DomainException>(action).Error.Code;

    [Fact]
    public void Request_GetsItsDeadline_AndMovesThroughItsSteps()
    {
        Assert.Equal("ops.legal.received_in_future", Code(() =>
            OperationsDataRequest.Log(Tenant, Guid.NewGuid(), OperationsDataRequestKind.See, Today.AddDays(1), "Copy", 30, Guid.NewGuid(), Now)));
        Assert.Equal("ops.legal.details_required", Code(() =>
            OperationsDataRequest.Log(Tenant, Guid.NewGuid(), OperationsDataRequestKind.See, Today, " ", 30, Guid.NewGuid(), Now)));

        OperationsDataRequest request = OperationsDataRequest.Log(Tenant, Guid.NewGuid(), OperationsDataRequestKind.Delete, Today, "Delete my data", 20, Guid.NewGuid(), Now);
        Assert.Equal(Today.AddDays(20), request.DueOn);
        Assert.True(request.Overdue(Today.AddDays(21)));
        request.Step(OperationsDataRequestStep.Exported, Now);
        request.Step(OperationsDataRequestStep.Answered, Now);
        Assert.False(request.Overdue(Today.AddDays(21)));
        Assert.Equal("ops.legal.step_invalid", Code(() => request.Step(OperationsDataRequestStep.Answered, Now)));
        request.Step(OperationsDataRequestStep.Closed, Now);
        Assert.Equal("ops.legal.step_invalid", Code(() => request.Step(OperationsDataRequestStep.Note, Now)));
        request.Step(OperationsDataRequestStep.Reopened, Now);
        Assert.Equal(OperationsDataRequestStatus.Open, request.Status);
        Assert.Equal("ops.legal.details_required", Code(() => OperationsDataRequestEntry.Write(request, OperationsDataRequestStep.Note, "", Guid.NewGuid(), Now)));
    }

    [Fact]
    public void Anonymise_ReplacesThePersonsDetails_KeepsTheCode_AndHappensOnce()
    {
        OperationsCustomer customer = OperationsCustomer.EnteredByStaff(Tenant, "Ana", "Pierre", "Ana Shop", EmailAddress.Create("ana@example.com"), "+50937120000", LanguageCode.En,
            "C1001", Now);
        customer.Anonymise(Now);

        Assert.Equal((OperationsLegalLimits.Removed, OperationsLegalLimits.Removed, (string?)null, string.Empty), (customer.FirstName, customer.LastName, customer.CompanyName, customer.Phone));
        Assert.Equal(OperationsLegalLimits.RemovedEmail(customer.Id), customer.Email.Value);
        Assert.Equal("C1001", customer.Code);
        Assert.Equal(OperationsCustomerStatus.Closed, customer.Status);
        Assert.Null(customer.HomeAddress);
        Assert.Equal(Now, customer.AnonymisedUtc);
        Assert.Equal("ops.legal.already_anonymised", Code(() => customer.Anonymise(Now)));
    }

    [Fact]
    public void NewCompany_AsksForAPrivacyNoticeFirst_AndTheAnswerPeriodStaysInBounds()
    {
        OperationsTenantSettings settings = OperationsTenantSettings.CreateDefault(Tenant, Now);
        Assert.True(settings.PrivacyBeforeSignUp);
        Assert.Equal(OperationsLegalLimits.DefaultAnswerDays, settings.DataRequestDays);
        Assert.Equal("ops.legal.answer_days_invalid", Code(() => settings.ChangeLegal(false, OperationsLegalLimits.MaxAnswerDays + 1, Now)));
        settings.ChangeLegal(false, 45, Now);
        Assert.False(settings.PrivacyBeforeSignUp);
        Assert.Equal(45, settings.DataRequestDays);
    }
}
