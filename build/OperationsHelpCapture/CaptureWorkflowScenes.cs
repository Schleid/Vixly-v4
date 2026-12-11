using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Counter;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureWorkflowScenes.cs
// PURPOSE:
// Renders populated real action forms for the Operations wiki.
// RESPONSIBILITIES:
// - Resolve explicit scene components and presentation samples.
// IMPORTANT NOTES:
// - Read-only loopback fixture, never registered in production.
// - Simulated display rights do not authorize any real operation.
// =========================================================
public static class CaptureWorkflowScenes
{
    public static (Type Component, Dictionary<string, object?> Parameters, bool Bare, string Title)? Build(
        string root, string slug, string language, IServiceProvider services)
    {
        using JsonDocument specifications = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "build/OperationsHelpCapture/workflow-scenes.json")));
        JsonElement? specification = specifications.RootElement.EnumerateArray().Cast<JsonElement?>().FirstOrDefault(s => s!.Value.GetProperty("slug").GetString() == slug);
        if (specification is not { } spec) return null;
        string componentName = spec.GetProperty("component").GetString()!;
        Type component = typeof(CounterPage).Assembly.GetTypes().Single(t => t.Name == componentName && typeof(IComponent).IsAssignableFrom(t));
        Dictionary<string, object?> parameters = [];
        foreach (PropertyInfo p in component.GetProperties().Where(p => p.GetCustomAttribute<ParameterAttribute>() is not null))
        {
            Type type = p.PropertyType;
            object? value = p.Name switch
            {
                "Company" => "Bluewater Shipping", "CurrencyCode" or "Currency" => "USD", "Language" => language,
                "WarehouseCode" => "MIA", "WarehouseName" => "Miami receiving warehouse", "Number" => "DEMO-0001",
                "CustomerName" => "Ana Pierre", "RecipientName" or "CollectorName" => "Marc Dubois",
                "CustomerPhone" or "RecipientPhone" => "+13055550100", "CommandKey" => "fictional-capture-only",
                "T" => services.GetRequiredService<IStringLocalizer<OperationsText>>(),
                "WarehouseId" => CaptureSample.Warehouse, "ShipmentId" or "DispatchId" or "RouteId" => CaptureSample.Record,
                "Today" or "From" or "To" or "ServiceDate" => type == typeof(string) ? "2026-11-11" : new DateOnly(2026, 11, 11),
                "UtcNow" => CaptureSample.Now, "Own" or "Planner" or "CanRecord" or "IsOwner" or "ViewerIsOwner" or "Succeeded" or "InPlan" or "Changeable" => true,
                "Ready" => 1, "Tries" => 3, _ => null
            };
            if (type == typeof(bool) && p.Name.StartsWith("Can", StringComparison.Ordinal)) value = true;
            if (type.IsEnum) value = EnumValue(type, p.Name);
            if (value is null && type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>)) value = List(type.GetGenericArguments()[0], p.Name);
            if (value is null && type.IsClass && type.Namespace?.StartsWith("Vixly.Operations.", StringComparison.Ordinal) == true)
                value = CaptureModelSamples.Make(type);
            if (value is not null) parameters[p.Name] = value;
        }
        CaptureWorkflowState.Configure(slug, component, parameters);
        if (spec.TryGetProperty("values", out JsonElement values))
            foreach (JsonProperty item in values.EnumerateObject())
            {
                Type type = component.GetProperty(item.Name)!.PropertyType;
                parameters[item.Name] = item.Value.ValueKind == JsonValueKind.Null ? null : type.IsEnum
                    ? Enum.Parse(type, item.Value.GetString()!) : JsonSerializer.Deserialize(item.Value.GetRawText(), type);
            }
        string title = spec.GetProperty("title").GetProperty(language).GetString()!;
        return (component, parameters, spec.GetProperty("bare").GetBoolean(), title);
    }

    private static object? List(Type type, string name)
    {
        if (type == typeof(string)) return name == "Services" ? new[] { "air_standard" } : name == "Types" ? new[] { "Box" } : null;
        if (type == typeof(Guid)) return new[] { CaptureSample.Warehouse };
        if (type.IsEnum) return Enum.GetValues(type);
        if (type.Namespace?.StartsWith("Vixly.Operations.", StringComparison.Ordinal) != true) return null;
        if (name is "Warehouses" or "AllWarehouses" or "Destinations" or "Origins" or "Services" or "Roles" or "Printers"
            or "Parcels" or "Rows" or "Staff" or "Supplies" or "Parties" or "Locations" or "Waiting" or "Drivers" or "Discrepancies")
            return CaptureModelSamples.List(type, CaptureModelSamples.Make(type));
        return null;
    }

    private static object? EnumValue(Type type, string name)
    {
        string? value = name switch { "WeightUnit" => "Pound", "DimensionUnit" => "Inch", "Status" => "Planned", "DeliveryModes" => "Pickup, HomeDelivery", _ => null };
        if (name is "Proofs" or "DeliveryModes") return Enum.ToObject(type, Enum.GetValues(type).Cast<object>().Aggregate(0, (a, b) => a | Convert.ToInt32(b)));
        return value is not null && Enum.TryParse(type, value, out object? result) ? result : Enum.GetValues(type).GetValue(0);
    }
}
