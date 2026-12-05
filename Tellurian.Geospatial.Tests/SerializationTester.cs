using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Tellurian.Geospatial.Tests;

static class SerializationTester<T>
{
    public static T? XmlSerializeAndDeserialize(T value)
    {
        using var m = new MemoryStream();
        var s = new DataContractSerializer(typeof(T));
        s.WriteObject(m, value);
        m.Flush();
        m.Position = 0;
        return (T?)s.ReadObject(m);
    }

    public static T? JsonSerializeAndDeserialize(T value)
    {
        var json = JsonSerializer.Serialize(value, TypeInfo);
        return JsonSerializer.Deserialize(json, TypeInfo);
    }

    private static JsonTypeInfo<T> TypeInfo =>
        (JsonTypeInfo<T>?)GeospatialJsonSerializerContext.Default.GetTypeInfo(typeof(T)) ??
        throw new InvalidOperationException($"{typeof(T).Name} is missing in {nameof(GeospatialJsonSerializerContext)}.");
}
