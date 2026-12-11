using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Tickets;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Exports;
using Vixly.Operations.Domain.Messaging;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.Exports;

// =========================================================
// FILE: OperationsDataExportControlHandler.cs
//
// PURPOSE:
// Queues the data export Control asked for, for a company whose account ended (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Find the Owner on file: the Owner in Operations, else the owner contact Platform holds
// - Queue the export for the job; it emails the Owner a link
// - Tell Control at once when there is nobody to send it to
//
// IMPORTANT NOTES:
// - Runs in the company’s scope, from the outbox
// - A replayed request never queues twice
// =========================================================
public sealed class OperationsDataExportControlHandler : IOperationsOutboxHandler
{
    public const string NoOwner = "ops.exports.no_owner";

    private readonly IOperationsDataExportRepository _exports;

    private readonly OperationsTicketPeople _people;

    private readonly IOperationsPlatformClient _platform;

    private readonly OperationsOutboxWriter _outbox;

    private readonly TimeProvider _timeProvider;

    public OperationsDataExportControlHandler(IOperationsDataExportRepository exports, OperationsTicketPeople people, IOperationsPlatformClient platform, OperationsOutboxWriter outbox,
        TimeProvider timeProvider)
    {
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _people = people ?? throw new ArgumentNullException(nameof(people));
        _platform = platform ?? throw new ArgumentNullException(nameof(platform));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public string MessageType => OperationsDataExportMessages.ControlRequested;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        Guid tenantId = message.TenantId ?? throw new DomainException(OperationsCommonErrors.TenantRequired);
        OperationsDataExportControlRequest request = OperationsOutboxWriter.Read<OperationsDataExportControlRequest>(message);

        if (await _exports.FindByPlatformRequestAsync(request.RequestId, cancellationToken) is not null)
        {
            return;
        }

        string? address = (await _people.OwnersAsync(cancellationToken)).Select(owner => owner.Email.Value).FirstOrDefault(email => !string.IsNullOrWhiteSpace(email))
            ?? (await _platform.GetTenantAsync(tenantId, cancellationToken))?.OwnerEmail;

        if (string.IsNullOrWhiteSpace(address))
        {
            _outbox.Write(OperationsDataExportMessages.Report, tenantId, request.RequestId,
                new OperationsDataExportReport(request.RequestId, OperationsDataExportReport.Failed, null, null, NoOwner));
            return;
        }

        _exports.Add(OperationsDataExport.ForControl(tenantId, request.RequestId, address, _timeProvider.GetUtcNow()));
    }
}
