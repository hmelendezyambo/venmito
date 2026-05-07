using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using System.Text.Json;
using System.Xml.Linq;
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

    public static async Task<List<T>?> TransformCsvFileIntoObject<T, TMap>(string filePath) 
    where T : class
    where TMap : ClassMap
    {
        if (!File.Exists(filePath))
            return null;

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null
        });

        csv.Context.RegisterClassMap<TMap>();

        return csv.GetRecords<T>().ToList();
    }

    public static async Task<List<T>?> TransformXmlFileIntoObject<T>(string filePath, string rootElement, Func<XElement, T> mapper)
    {
        if (!File.Exists(filePath))
            return null;

        var xml = await File.ReadAllTextAsync(filePath);
        var doc = XDocument.Parse(xml);

        return doc.Root?
            .Elements(rootElement)
            .Select(mapper)
            .ToList();
    }

    public static void WriteToJson(string filePath, List<Person> people, List<Promotion> promotions, List<Transaction> transactions, List<Transfer> transfers)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        var options = new JsonSerializerOptions { WriteIndented = true };

        var data = new
        {
            People = people,
            Promotions = promotions,
            Transactions = transactions,
            Transfers = transfers.Where(t => t.IsTransferValid).ToList()
        };

        var json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(filePath, json);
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