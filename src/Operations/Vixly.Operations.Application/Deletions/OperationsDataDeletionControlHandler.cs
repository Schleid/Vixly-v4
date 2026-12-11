using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Deletions;
using Vixly.Operations.Domain.Messaging;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.Deletions;

// =========================================================
// FILE: OperationsDataDeletionControlHandler.cs
//
// PURPOSE:
// Records Control’s request to delete a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Add the deletion once; the job runs it
//
// IMPORTANT NOTES:
// - A replayed request never makes a second one
// =========================================================
public sealed class OperationsDataDeletionControlHandler : IOperationsOutboxHandler
{
    private readonly IOperationsDataDeletionRepository _deletions;

    private readonly TimeProvider _timeProvider;

    public OperationsDataDeletionControlHandler(IOperationsDataDeletionRepository deletions, TimeProvider timeProvider)
    {
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public string MessageType => OperationsDataDeletionMessages.ControlRequested;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        Guid tenantId = message.TenantId ?? throw new DomainException(OperationsCommonErrors.TenantRequired);
        OperationsDataDeletionRequest request = OperationsOutboxWriter.Read<OperationsDataDeletionRequest>(message);

        if (await _deletions.FindByPlatformRequestAsync(request.RequestId, cancellationToken) is null)
        {
            _deletions.Add(OperationsDataDeletion.Request(tenantId, request.RequestId, _timeProvider.GetUtcNow()));
        }
    }
}
