namespace Vixly.Operations.Domain.Delivery;

// =========================================================
// FILE: OperationsDriverNearbyChannel.cs
//
// PURPOSE:
// How the customer is told the driver is close (driver and customer apps design 2026-12-10, A-14).
//
// RESPONSIBILITIES:
// - Name the company's three choices
//
// IMPORTANT NOTES:
// - Not stored as such: text is the text notice DriverNearby, both adds the email (OperationsTenantSettings)
// - By text only to customers who chose texts and when the company's text account works; otherwise by email
// =========================================================
public enum OperationsDriverNearbyChannel
{
    Email = 1,
    Text = 2,
    Both = 3
}
