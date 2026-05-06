using System.Text.Json;
using System.Text.Json.Serialization;
using static venmito.Enumerations.Enumerations;

namespace venmito.Converters;

public class StringToDevicesListConverter : JsonConverter<List<Devices>>
{
    private static readonly Dictionary<string, Devices> _map = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Android", Devices.Android },
        { "Iphone",  Devices.iPhone  },
        { "Desktop", Devices.Desktop }
    };

    public override List<Devices> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var result = new List<Devices>();

        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("Expected start of array for devices.");

        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            var value = reader.GetString();
            if (value != null && _map.TryGetValue(value, out var device))
                result.Add(device);
        }

        return result;
    }

    public override void Write(Utf8JsonWriter writer, List<Devices> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var device in value)
            writer.WriteStringValue(device.ToString());
        writer.WriteEndArray();
    }
}