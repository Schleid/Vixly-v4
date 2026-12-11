using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsPersonData.cs
//
// PURPOSE:
// One customer's data across the company's records, for a data request (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Say what stops the data being anonymised (open shipment, amount owed, open claim)
// - Write the customer's rows as a ZIP of CSV files
// - Remove the traces the account leaves (sessions, links, text log)
//
// IMPORTANT NOTES:
// - The customer record itself is anonymised by the domain (OperationsCustomer.Anonymise)
// - Numbers, amounts, dates, taxes and payments stay: the law needs them
// =========================================================
public interface IOperationsPersonData
{
    Task<IReadOnlyList<Error>> BlockersAsync(Guid customerId, CancellationToken cancellationToken);

    Task<byte[]> ExportAsync(Guid customerId, string language, string companyName, DateTimeOffset utcNow, CancellationToken cancellationToken);

    Task RemoveTracesAsync(Guid customerId, CancellationToken cancellationToken);
}
