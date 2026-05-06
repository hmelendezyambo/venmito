using System.Text.Json;
using System.Text.Json.Serialization;
using venmito.Helpers;

namespace venmito.Converters;

public class PhoneNumberConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return GlobalHelper.CleanPhoneNumber(reader.GetString());
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}