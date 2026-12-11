using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsDataRequestEntry.cs
//
// PURPOSE:
// One line of a person's data request record: a note, the export, the anonymisation, answered, closed or reopened (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Record what was done, by whom and when
//
// IMPORTANT NOTES:
// - Lines are added, never edited or removed
// =========================================================
public sealed class OperationsDataRequestEntry : OperationsEntity
{
    private OperationsDataRequestEntry()
    {
        Note = string.Empty;
    }

    private OperationsDataRequestEntry(Guid tenantId, Guid requestId, OperationsDataRequestStep step, string note, Guid userId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        DataRequestId = requestId;
        Step = step;
        Note = note;
        CreatedByUserId = userId;
    }

    public Guid DataRequestId { get; private set; }

    public OperationsDataRequestStep Step { get; private set; }

    public string Note { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public static OperationsDataRequestEntry Write(OperationsDataRequest request, OperationsDataRequestStep step, string? note, Guid userId, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!Enum.IsDefined(step) || userId == Guid.Empty)
        {
            throw new DomainException(OperationsPrivacyErrors.StepInvalid);
        }

        return new OperationsDataRequestEntry(request.TenantId, request.Id, step, Text(note), userId, utcNow);
    }

    public static string Text(string? value)
    {
        string text = value?.Trim() ?? string.Empty;

        if (text.Length == 0)
        {
            throw new DomainException(OperationsPrivacyErrors.DetailsRequired);
        }

        return text.Length <= OperationsLegalLimits.TextMaxLength ? text : throw new DomainException(OperationsPrivacyErrors.TextTooLong);
    }
}
