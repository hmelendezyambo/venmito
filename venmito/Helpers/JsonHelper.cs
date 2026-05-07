using System.Text.Json;
using System.Text.Json.Nodes;

namespace venmito.Helpers;

public static class JsonHelper
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true
    };
    public static List<T> ReadNode<T>(string nodeName) where T : new()
    {
        var filePath = GlobalHelper.GetJsonFullPath();

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"JSON file not found at path: {filePath}");

        var json = File.ReadAllText(filePath);
        var root = JsonNode.Parse(json)
            ?? throw new InvalidOperationException("Failed to parse JSON file.");

        var node = root[nodeName]
            ?? throw new ArgumentException($"Node '{nodeName}' not found in JSON.");

        return node.Deserialize<List<T>>(_options) ?? [];
    }
}