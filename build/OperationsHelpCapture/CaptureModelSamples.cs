using System.Collections;
using System.Reflection;
using Vixly.Operations.Domain.Settings;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureModelSamples.cs
// PURPOSE:
// Supplies fictional populated presentation states for task forms.
// RESPONSIBILITIES:
// - Keep screenshots on the real controls with recognizable data.
// IMPORTANT NOTES:
// - Reflection is confined to this development capture project.
// - No use case executes and no repository or provider is present.
// =========================================================
public static class CaptureModelSamples
{
    private static readonly Dictionary<string, Type> Types = AppDomain.CurrentDomain.GetAssemblies()
        .Where(a => a.GetName().Name?.StartsWith("Vixly.", StringComparison.Ordinal) == true)
        .SelectMany(a => a.GetTypes()).Where(t => t.IsPublic && !t.IsGenericType && !t.Name.Contains('<'))
        .GroupBy(t => t.Name).ToDictionary(g => g.Key, g => g.First());

    public static Type Type(string name) => Types.TryGetValue(name, out Type? result) ? result : throw new InvalidOperationException("Unknown sample model " + name);

    public static object Make(Type type, int depth = 0)
    {
        if (type == typeof(OperationsTenantSettings)) return OperationsTenantSettings.CreateDefault(CaptureSample.Tenant, CaptureSample.Now);
        if (type.FullName == "Vixly.Operations.Domain.Billing.OperationsInvoice") return CapturePaymentData.Invoice();
        object model = CaptureSample.Create(type);
        foreach (PropertyInfo p in type.GetProperties().Where(p => p.CanWrite && p.GetIndexParameters().Length == 0))
        {
            object? value = p.Name switch
            {
                "Id" or "ParcelId" or "ShipmentId" or "DispatchId" or "RouteId" => CaptureSample.Record,
                "TenantId" => CaptureSample.Tenant, "CustomerId" => CaptureSample.Customer, "WarehouseId" or "OriginWarehouseId" => CaptureSample.Warehouse,
                "Number" => "DEMO-0001", "CarrierTrackingNumber" or "TrackingNumber" => "DEMO-PACKAGE-001", "Carrier" => "UPS",
                "Code" => type.Name.Contains("ShippingService", StringComparison.Ordinal) ? "air_standard" : "C00001", "CustomerCode" => "C00001", "WarehouseCode" or "Origin" or "FromCode" => "MIA",
                "Mode" => "air", "Term" => "monthly", "Result" => "passed", "Kind" when p.PropertyType == typeof(string) => "desktop",
                "Destination" or "DestinationCode" => "PAP", "DestinationCountryCode" or "CountryCode" => "HT",
                "Name" => type.Name.Contains("Supply", StringComparison.Ordinal) ? "Small packing box" : type.Name.Contains("Role", StringComparison.Ordinal) ? "Warehouse clerk" : "Ana Pierre",
                "FullName" or "CustomerName" => "Ana Pierre", "FirstName" => "Ana", "LastName" => "Pierre",
                "RecipientName" or "CollectorName" => "Marc Dubois", "DisplayName" or "CompanyName" => "Bluewater Shipping",
                "Phone" or "CustomerPhone" or "RecipientPhone" => "+13055550100", "Email" or "CustomerEmail" => "ana@example.com",
                "CurrencyCode" or "Currency" => "USD", "Language" or "DefaultLanguage" => "en", "ServiceCode" => "air_standard",
                "DeclaredContents" or "Contents" => "Cotton shirts", "DeclaredValue" => 30m,
                "WeightKg" => 0.454m, "LengthCm" => 20.32m, "WidthCm" => 15.24m, "HeightCm" => 10.16m,
                "ParcelCount" or "Entered" or "Ready" or "Quantity" => 1, "Good" or "HasInstructions" or "CanServe" or "IsActive" or "Succeeded" => true,
                "Revenue" => 30m, "CarrierCost" => 12m, "DirectCost" => 3m, "Amount" or "Due" or "Owed" or "Balance" => 10m,
                "Status" => Status(type.Name, p.PropertyType), "Reason" or "Note" => "Fictional training example",
                _ => null
            };
            if (p.PropertyType == typeof(bool) && p.Name.StartsWith("Can", StringComparison.Ordinal)) value = true;
            if (value is not null && Assignable(p.PropertyType, value, out object? converted)) p.SetValue(model, converted);
            else if (depth < 4 && p.GetValue(model) is null && p.PropertyType.IsClass && !p.PropertyType.IsAbstract
                && p.PropertyType.Namespace?.StartsWith("Vixly.Operations.", StringComparison.Ordinal) == true && p.Name is not ("Error" or "Change" or "Outside"))
                p.SetValue(model, Make(p.PropertyType, depth + 1));
            if (type.Name == "GetOperationsAccountPaymentDeskResponse" && p.Name == "Items")
                p.SetValue(model, List(p.PropertyType.GetGenericArguments()[0], CapturePaymentData.Invoice()));
            if (type.Name == "OperationsBillingView" && p.Name == "Invoices")
            {
                Type item = p.PropertyType.GetGenericArguments()[0];
                p.SetValue(model, List(item, Make(item, depth + 1)));
            }
            if (p.PropertyType.IsEnum && !Enum.IsDefined(p.PropertyType, p.GetValue(model)!))
                p.SetValue(model, Enum.GetValues(p.PropertyType).GetValue(0));
            if (p.Name == "Zone" && p.PropertyType == typeof(string)) p.SetValue(model, "storage");
        }
        return model;
    }

    public static Array List(Type element, params object[] values)
    {
        Array array = Array.CreateInstance(element, values.Length);
        for (int i = 0; i < values.Length; i++) array.SetValue(values[i], i);
        return array;
    }

    private static object? Status(string model, Type type)
    {
        if (type == typeof(string)) return "active";
        string desired = model switch
        {
            "OperationsInspection" => "InProgress", "OperationsDispatch" => "Planned", "OperationsParcel" => "Received",
            "OperationsCustomer" or "OperationsStaffMember" => "Active", "OperationsDeliveryStopRow" => "Waiting",
            _ => "Open"
        };
        return type.IsEnum && Enum.TryParse(type, desired, out object? status) ? status : type.IsEnum ? Enum.GetValues(type).GetValue(0) : null;
    }

    private static bool Assignable(Type type, object value, out object? result)
    {
        Type underlying = Nullable.GetUnderlyingType(type) ?? type;
        result = value;
        if (underlying.IsInstanceOfType(value)) return true;
        if (value is string text && underlying.GetMethod("Create", BindingFlags.Public | BindingFlags.Static, [typeof(string)]) is { } factory)
        { result = factory.Invoke(null, [text]); return true; }
        if (value is int number && underlying == typeof(decimal)) { result = (decimal)number; return true; }
        return false;
    }
}
