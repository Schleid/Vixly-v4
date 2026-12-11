namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDomainRecords.cs
//
// PURPOSE:
// Reads a domain's sending records, so the company knows whether its emails may land in spam (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Read a domain's SPF and DMARC records
//
// IMPORTANT NOTES:
// - Checked: false when the lookup could not be made; the records are then unknown, not missing
// =========================================================
public interface IOperationsDomainRecords
{
    Task<OperationsDomainRecordsAnswer> ReadAsync(string domain, CancellationToken cancellationToken);
}
