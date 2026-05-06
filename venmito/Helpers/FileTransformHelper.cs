using System.Text.Json;
using venmito.Classes;
using venmito.Converters;
using YamlDotNet.Serialization;

namespace venmito.Helpers;

public static class FileTransformHelper
{
    public static async Task<List<T>?> TransformJsonFileIntoObject<T>(string filePath) where T : class
    {
        if (!File.Exists(filePath))
            return null;

        var json = await File.ReadAllTextAsync(filePath);

        if (!IsValidJson(json))
            return null;

        return JsonSerializer.Deserialize<List<T>>(json);
    }

    public static async Task<List<T>?> TransformYamlFileIntoObject<T>(string filePath) where T : class
    {
        if (!File.Exists(filePath))
            return null;

        var yaml = await File.ReadAllTextAsync(filePath);

        var deserializer = new DeserializerBuilder()
            .WithTypeConverter(new PersonYamlConverter())
            .Build();

        return deserializer.Deserialize<List<T>>(yaml);
    }

    private static bool IsValidJson(string json)
    {
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(json);

            JsonDocument.Parse(json);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}