using System.Text.Json;
using System.Text.Json.Nodes;
using venmito.Classes;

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

    public static (List<Person> People, List<Promotion> Promotions, List<Transaction> Transactions, List<Transfer> Transfers) ReadAll()
    {
        var filePath = GlobalHelper.GetJsonFullPath();

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"JSON file not found at path: {filePath}");

        var json = File.ReadAllText(filePath);
        var root = JsonNode.Parse(json)
            ?? throw new InvalidOperationException("Failed to parse JSON file.");

        var people = root["People"]?.Deserialize<List<Person>>(_options) ?? [];
        var promotions = root["Promotions"]?.Deserialize<List<Promotion>>(_options) ?? [];
        var transactions = root["Transactions"]?.Deserialize<List<Transaction>>(_options) ?? [];
        var transfers = root["Transfers"]?.Deserialize<List<Transfer>>(_options) ?? [];

        // re-wire back-references in memory (these are [JsonIgnore] on the classes)
        var phoneIndex = people.ToDictionary(p => p.PhoneNumber, StringComparer.OrdinalIgnoreCase);
        var idIndex = people.ToDictionary(p => p.Id);

        promotions.ForEach(pr => pr.Person = phoneIndex.GetValueOrDefault(pr.PhoneNumber)
            ?? people.FirstOrDefault(p => p.Email.Equals(pr.ClientEmail, StringComparison.OrdinalIgnoreCase)));

        transactions.ForEach(t => t.Person = phoneIndex.GetValueOrDefault(t.PhoneNumber));

        transfers.ForEach(t =>
        {
            t.Sender = idIndex.GetValueOrDefault(t.SenderId);
            t.Recipient = idIndex.GetValueOrDefault(t.RecipientId);
        });

        return (people, promotions, transactions, transfers);
    }
}