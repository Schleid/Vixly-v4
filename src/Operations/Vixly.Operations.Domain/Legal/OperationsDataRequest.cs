using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsDataRequest.cs
//
// PURPOSE:
// A request from one of the company's customers about their personal data (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Record who asked (the customer), what, when it arrived, its deadline and the details
// - Move through answered and closed; a closed request can be reopened
//
// IMPORTANT NOTES:
// - The company is the controller and answers; Vixly gives the tools (export, anonymise)
// - Every step is also a line in the record (OperationsDataRequestEntry), never edited
// =========================================================
public sealed class OperationsDataRequest : OperationsEntity
{
    private OperationsDataRequest()
    {
        Details = string.Empty;
    }

    private OperationsDataRequest(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Details = string.Empty;
    }

    public Guid CustomerId { get; private set; }

    public OperationsDataRequestKind Kind { get; private set; }

    public DateOnly ReceivedOn { get; private set; }

    public DateOnly DueOn { get; private set; }

    public string Details { get; private set; }

    public OperationsDataRequestStatus Status { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public bool Overdue(DateOnly today) => Status == OperationsDataRequestStatus.Open && DueOn < today;

    public static OperationsDataRequest Log(Guid tenantId, Guid customerId, OperationsDataRequestKind kind, DateOnly receivedOn, string? details, int answerDays, Guid userId, DateTimeOffset utcNow)
    {
        if (!Enum.IsDefined(kind) || customerId == Guid.Empty || userId == Guid.Empty)
        {
            throw new DomainException(OperationsPrivacyErrors.StepInvalid);
        }

        if (receivedOn > DateOnly.FromDateTime(utcNow.UtcDateTime))
        {
            throw new DomainException(OperationsPrivacyErrors.ReceivedInFuture);
        }

        return new OperationsDataRequest(tenantId, utcNow)
        {
            CustomerId = customerId,
            Kind = kind,
            ReceivedOn = receivedOn,
            DueOn = receivedOn.AddDays(Math.Clamp(answerDays, 1, OperationsLegalLimits.MaxAnswerDays)),
            Details = OperationsDataRequestEntry.Text(details),
            Status = OperationsDataRequestStatus.Open,
            CreatedByUserId = userId
        };
    }

    // A step moves the request on; a note, an export or an anonymisation changes nothing but the record.
    public void Step(OperationsDataRequestStep step, DateTimeOffset utcNow)
    {
        Status = step switch
        {
            OperationsDataRequestStep.Note or OperationsDataRequestStep.Exported or OperationsDataRequestStep.Anonymised when Status != OperationsDataRequestStatus.Closed => Status,
            OperationsDataRequestStep.Answered when Status == OperationsDataRequestStatus.Open => OperationsDataRequestStatus.Answered,
            OperationsDataRequestStep.Closed when Status != OperationsDataRequestStatus.Closed => OperationsDataRequestStatus.Closed,
            OperationsDataRequestStep.Reopened when Status == OperationsDataRequestStatus.Closed => OperationsDataRequestStatus.Open,
            _ => throw new DomainException(OperationsPrivacyErrors.StepInvalid)
        };
        MarkAsModified(utcNow);
    }
}
