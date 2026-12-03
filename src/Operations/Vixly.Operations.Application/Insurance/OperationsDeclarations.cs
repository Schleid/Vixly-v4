using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Insurance;

namespace Vixly.Operations.Application.Insurance;

// =========================================================
// FILE: OperationsDeclarations.cs
//
// PURPOSE:
// The declarations to the insurer: which certificates go on a period, and the file of a declaration (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Find the live certificates of shipments booked before the end of the period that were never declared
// - Fix a certificate still provisional from its shipment: the parcels' declared values and the insurance on its invoice
// - Build the declaration's file: one row per certificate, with the shipment's number, booking day and route
//
// IMPORTANT NOTES:
// - Shipments booked before 2026-11-08 kept a provisional certificate (booking did not fix it then); they are fixed here, once
// - A provisional certificate whose shipment has no invoice yet waits for the next declaration
// - The caller saves
// =========================================================
public sealed class OperationsDeclarations
{
    // The columns of the file, in order; their words are ui.declarations.column.{key} (the CSV and the PDF).
    public static readonly IReadOnlyList<string> Columns = new[] { "certificate", "shipment", "booked", "from", "to", "mode", "value", "premium", "currency" };

    private readonly IOperationsInsuranceRepository _insurance;

    private readonly IOperationsReceivingRepository _receiving;

    private readonly IOperationsBillingRepository _billing;

    private readonly IOperationsLocationRepository _locations;

    public OperationsDeclarations(IOperationsInsuranceRepository insurance, IOperationsReceivingRepository receiving, IOperationsBillingRepository billing,
        IOperationsLocationRepository locations)
    {
        _insurance = insurance ?? throw new ArgumentNullException(nameof(insurance));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
    }

    public async Task<IReadOnlyList<OperationsInsuranceCertificate>> ToDeclareAsync(Guid policyId, DateTimeOffset bookedBefore, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        List<OperationsInsuranceCertificate> ready = new();

        foreach (OperationsInsuranceCertificate certificate in await _insurance.ListToDeclareAsync(policyId, bookedBefore, cancellationToken))
        {
            if (certificate.Status == OperationsCertificateStatus.Provisional && await _billing.FindShipmentInvoiceAsync(certificate.ShipmentId, cancellationToken) is { } invoice)
            {
                IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> parcels =
                    Vixly.Operations.Application.Shipments.OperationsShipmentBooking.Counted(await _receiving.ListShipmentParcelsAsync(certificate.ShipmentId, cancellationToken));
                certificate.MakeFinal(parcels.Sum(parcel => parcel.DeclaredValue ?? 0m),
                    invoice.Lines.Where(line => line.ChargeKind == Vixly.Operations.Domain.Charges.OperationsChargeLineKind.Insurance).Sum(line => line.Amount), invoice.CurrencyCode, utcNow);
            }

            if (certificate.Status == OperationsCertificateStatus.Final)
            {
                ready.Add(certificate);
            }
        }

        return ready;
    }

    public async Task<OperationsDeclarationDocument> DocumentAsync(OperationsInsuranceDeclaration declaration, OperationsInsurancePolicy policy, string companyName,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(policy);
        IReadOnlyList<OperationsInsuranceCertificate> certificates = await _insurance.ListDeclaredAsync(declaration.Id, cancellationToken);
        Dictionary<Guid, Vixly.Operations.Domain.Shipments.OperationsShipment> shipments = (await _receiving.ListShipmentsAsync(certificates.Select(item => item.ShipmentId).ToList(), cancellationToken))
            .ToDictionary(item => item.Id);
        Dictionary<Guid, string> codes = (await _locations.ListWarehousesAsync(cancellationToken)).ToDictionary(item => item.Id, item => item.Code);
        List<OperationsDeclarationRow> rows = certificates.Select(certificate =>
        {
            shipments.TryGetValue(certificate.ShipmentId, out Vixly.Operations.Domain.Shipments.OperationsShipment? shipment);
            return new OperationsDeclarationRow(certificate.Number, shipment?.Number ?? string.Empty,
                shipment?.BookedUtc is { } booked ? DateOnly.FromDateTime(booked.UtcDateTime) : null,
                shipment is not null && codes.TryGetValue(shipment.OriginWarehouseId, out string? from) ? from : string.Empty,
                shipment?.DestinationWarehouseId is { } to && codes.TryGetValue(to, out string? toCode) ? toCode : string.Empty,
                certificate.Mode.ToString(), certificate.DeclaredValue ?? 0m, certificate.Premium ?? 0m, certificate.CurrencyCode ?? policy.CurrencyCode);
        }).ToList();
        return new OperationsDeclarationDocument(companyName, policy.Name, policy.PolicyNumber, policy.InsurerName, declaration.PeriodFrom, declaration.PeriodTo, declaration.CreatedUtc,
            declaration.SentUtc, rows);
    }

    // The CSV the insurer imports: a header in the reader's words, then one line per shipment; amounts with a dot, dates as yyyy-MM-dd.
    public static byte[] Csv(OperationsDeclarationDocument document, IReadOnlyList<string> header)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(header);
        System.Text.StringBuilder csv = new();
        csv.Append(string.Join(",", header.Select(Cell))).Append("\r\n");

        foreach (OperationsDeclarationRow row in document.Rows)
        {
            csv.Append(string.Join(",", new[]
            {
                row.Certificate, row.Shipment, row.BookedOn?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty, row.From, row.To, row.Mode,
                row.DeclaredValue.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), row.Premium.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                row.CurrencyCode
            }.Select(Cell))).Append("\r\n");
        }

        return System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    // Quoted when needed; a cell that starts like a formula is made plain text (spreadsheet injection).
    private static string Cell(string value)
    {
        string text = value.Length > 0 && "=+-@\t\r".Contains(value[0], StringComparison.Ordinal) ? "'" + value : value;
        return text.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0 ? "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : text;
    }
}
