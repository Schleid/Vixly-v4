using System.Reflection;
using System.Runtime.CompilerServices;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureSample.cs
// PURPOSE:
// Builds explicit in-memory presentation samples for screenshots.
// RESPONSIBILITIES:
// - Populate the real component models without persistence.
// IMPORTANT NOTES:
// - Capture-only: never register this in an application host.
// - Samples are presentation states, not validated transactions.
// - Unknown or read-only property assignments fail immediately.
// =========================================================
public static class CaptureSample
{
    public static readonly Guid Tenant = Guid.Parse("11111111-1111-4111-8111-111111111111");
    public static readonly Guid Warehouse = Guid.Parse("22222222-2222-4222-8222-222222222222");
    public static readonly Guid Customer = Guid.Parse("33333333-3333-4333-8333-333333333333");
    public static readonly Guid Record = Guid.Parse("44444444-4444-4444-8444-444444444444");
    public static readonly DateTimeOffset Now = new(2026, 11, 11, 12, 0, 0, TimeSpan.Zero);

    public static T Create<T>(params (string Name, object? Value)[] values) where T : class
        => (T)Create(typeof(T), values);

    public static object Create(Type modelType, params (string Name, object? Value)[] values)
    {
        object result;
        try { result = Activator.CreateInstance(modelType, true)!; }
        catch (MissingMethodException) { result = RuntimeHelpers.GetUninitializedObject(modelType); }
        foreach (PropertyInfo property in modelType.GetProperties().Where(p => p.CanWrite && p.GetIndexParameters().Length == 0))
        {
            Type type = property.PropertyType;
            object? value = type == typeof(string) ? "" : type == typeof(DateTimeOffset) ? Now
                : type == typeof(DateOnly) ? new DateOnly(2026, 11, 11) : type == typeof(Guid) ? Record : null;
            if (type.IsGenericType)
            {
                Type definition = type.GetGenericTypeDefinition();
                Type[] args = type.GetGenericArguments();
                if (definition == typeof(IReadOnlyList<>) || definition == typeof(IEnumerable<>) || definition == typeof(IList<>)) value = Array.CreateInstance(args[0], 0);
                if (definition == typeof(IReadOnlyDictionary<,>) || definition == typeof(IDictionary<,>)) value = Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(args));
                if (definition == typeof(IReadOnlySet<>)) value = Activator.CreateInstance(typeof(HashSet<>).MakeGenericType(args));
            }
            if (value is not null) property.SetValue(result, value);
        }
        Set(result, values);
        return result;
    }

    public static void Set(object target, params (string Name, object? Value)[] values)
    {
        foreach ((string name, object? value) in values)
        {
            PropertyInfo property = target.GetType().GetProperty(name)
                ?? throw new InvalidOperationException("Unknown sample property: " + target.GetType().Name + "." + name);
            if (!property.CanWrite) throw new InvalidOperationException("Read-only sample property: " + name);
            object? assigned = value is string text && property.PropertyType.IsEnum ? Enum.Parse(property.PropertyType, text) : value;
            property.SetValue(target, assigned);
        }
    }
}
