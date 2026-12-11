namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsPushSender.cs
//
// PURPOSE:
// Sends a push notification to one staff phone (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Word the notification in the reader's language from its kind and values, and send it
// - Say whether it went, whether the phone's token is gone, or whether it failed
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure (Firebase Cloud Messaging); off when no key is set
// - Best effort: a failure is logged and never retried (the pages show the same news)
// =========================================================
public interface IOperationsPushSender
{
    bool IsConfigured { get; }

    Task<OperationsPushResult> SendAsync(OperationsPushMessage message, CancellationToken cancellationToken);
}
