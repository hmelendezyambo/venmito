using System.Text.Json;
using System.Text.Json.Serialization;

namespace venmito.Converters;

public class LocationConverter : JsonConverter<(string City, string Country)>
{
    public override (string City, string Country) Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? city = null, country = null;

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (root.TryGetProperty("City", out var cityProp))
            city = cityProp.GetString();

        if (root.TryGetProperty("Country", out var countryProp))
            country = countryProp.GetString();

        return (city ?? string.Empty, country ?? string.Empty);
    }

    public override void Write(Utf8JsonWriter writer, (string City, string Country) value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("City", value.City);
        writer.WriteString("Country", value.Country);
        writer.WriteEndObject();
    }
}