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

    public static void WriteToXlsx(string filePath, List<Person> people, List<Promotion> promotions, List<Transaction> transactions, List<Transfer> transfers)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        using var workbook = new XLWorkbook();

        // --- People sheet ---
        var peopleSheet = workbook.Worksheets.Add("People");
        peopleSheet.Cell(1, 1).InsertTable(
            people.Select(p => new
            {
                p.Id,
                p.FirstName,
                p.LastName,
                p.PhoneNumber,
                p.Email,
                p.City,
                p.Country,
                DateOfBirth = p.DateOfBirth.ToString("yyyy-MM-dd"),
                Devices = string.Join(", ", p.Devices?.Select(d => d.ToString()) ?? [])
            }));

        // --- Promotions sheet ---
        var promotionsSheet = workbook.Worksheets.Add("Promotions");
        promotionsSheet.Cell(1, 1).InsertTable(
            promotions.Select(pr => new
            {
                pr.Id,
                pr.ClientEmail,
                pr.PhoneNumber,
                pr.Brand,
                pr.Responded,
                Date = pr.Date?.ToString("yyyy-MM-dd") ?? string.Empty
            }));

        // --- Transactions sheet ---
        var transactionsSheet = workbook.Worksheets.Add("Transactions");
        transactionsSheet.Cell(1, 1).InsertTable(
            transactions.Select(t => new
            {
                t.Id,
                t.PhoneNumber,
                t.StoreName,
                Date = t.Date.ToString("yyyy-MM-dd"),
                Items = string.Join("; ", t.Items?.Select(i => $"{i.Name} x{i.Quantity} @ {i.PricePerItem:C}") ?? []),
                TotalAmount = t.Items?.Sum(i => i.Price) ?? 0
            }));

        // --- Transfers sheet ---
        var transfersSheet = workbook.Worksheets.Add("Transfers");
        transfersSheet.Cell(1, 1).InsertTable(
            transfers.Where(t => t.IsTransferValid).Select(t => new
            {
                t.SenderId,
                t.RecipientId,
                t.Amount,
                Date = t.Date?.ToString("yyyy-MM-dd") ?? string.Empty
            }));

        workbook.SaveAs(filePath);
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