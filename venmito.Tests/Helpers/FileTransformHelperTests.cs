using System.Text.Json;
using venmito.Classes;
using venmito.Converters;
using venmito.Helpers;

namespace venmito.Tests.Helpers;

public class FileTransformHelperTests : IDisposable
{
    private readonly List<string> _tempFiles = [];

    private string CreateTempFile(string content, string extension = ".tmp")
    {
        var path = Path.GetTempFileName() + extension;
        File.WriteAllText(path, content);
        _tempFiles.Add(path);
        return path;
    }

    public void Dispose()
    {
        foreach (var f in _tempFiles)
            if (File.Exists(f)) File.Delete(f);
    }

    // ── TransformJsonFileIntoObject ───────────────────────────────────────────

    [Fact]
    public async Task TransformJsonFileIntoObject_ValidFile_ReturnsObjects()
    {
        var json = "[{\"Id\":1,\"Brand\":\"BrandA\",\"Responded\":true}]";
        var path = CreateTempFile(json, ".json");

        var result = await FileTransformHelper.TransformJsonFileIntoObject<Promotion>(path);

        result.Should().NotBeNull();
        result!.Should().HaveCount(1);
        result[0].Brand.Should().Be("BrandA");
    }

    [Fact]
    public async Task TransformJsonFileIntoObject_FileNotFound_ReturnsNull()
    {
        var result = await FileTransformHelper.TransformJsonFileIntoObject<Promotion>("nonexistent.json");
        result.Should().BeNull();
    }

    [Fact]
    public async Task TransformJsonFileIntoObject_InvalidJson_ReturnsNull()
    {
        var path = CreateTempFile("NOT VALID JSON", ".json");
        var result = await FileTransformHelper.TransformJsonFileIntoObject<Promotion>(path);
        result.Should().BeNull();
    }

    [Fact]
    public async Task TransformJsonFileIntoObject_EmptyArray_ReturnsEmptyList()
    {
        var path = CreateTempFile("[]", ".json");
        var result = await FileTransformHelper.TransformJsonFileIntoObject<Promotion>(path);
        result.Should().NotBeNull();
        result!.Should().BeEmpty();
    }

    // ── TransformYamlFileIntoObject ───────────────────────────────────────────

    [Fact]
    public async Task TransformYamlFileIntoObject_ValidFile_ReturnsPeople()
    {
        var yaml = """
            - id: 1
              name: Jane Smith
              city: "Miami, USA"
              phone: 555-123-4567
              email: jane@example.com
              dob: January 01, 1990
              Android: 1
            """;
        var path = CreateTempFile(yaml, ".yaml");

        var result = await FileTransformHelper.TransformYamlFileIntoObject<Person>(path);

        result.Should().NotBeNull();
        result!.Should().HaveCount(1);
        result[0].FirstName.Should().Be("Jane");
        result[0].LastName.Should().Be("Smith");
    }

    [Fact]
    public async Task TransformYamlFileIntoObject_FileNotFound_ReturnsNull()
    {
        var result = await FileTransformHelper.TransformYamlFileIntoObject<Person>("nonexistent.yaml");
        result.Should().BeNull();
    }

    // ── TransformCsvFileIntoObject ────────────────────────────────────────────

    [Fact]
    public async Task TransformCsvFileIntoObject_ValidFile_ReturnsPromotions()
    {
        var csv = "id,client_email,telephone,promotion,responded,promotion_date\n1,a@b.com,555-123-4567,BrandX,Yes,2023-01-15";
        var path = CreateTempFile(csv, ".csv");

        var result = await FileTransformHelper.TransformCsvFileIntoObject<Promotion, PromotionCsvMap>(path);

        result.Should().NotBeNull();
        result!.Should().HaveCount(1);
        result[0].Brand.Should().Be("BrandX");
        result[0].Responded.Should().BeTrue();
    }

    [Fact]
    public async Task TransformCsvFileIntoObject_FileNotFound_ReturnsNull()
    {
        var result = await FileTransformHelper.TransformCsvFileIntoObject<Promotion, PromotionCsvMap>("nonexistent.csv");
        result.Should().BeNull();
    }

    [Fact]
    public async Task TransformCsvFileIntoObject_TransferCsv_ReturnsTransfers()
    {
        var csv = "sender_id,recipient_id,amount,date\n1,2,50.00,2023-03-10";
        var path = CreateTempFile(csv, ".csv");

        var result = await FileTransformHelper.TransformCsvFileIntoObject<Transfer, TransferCsvMap>(path);

        result.Should().NotBeNull();
        result![0].SenderId.Should().Be(1);
        result[0].Amount.Should().Be(50.00m);
    }

    // ── TransformXmlFileIntoObject ────────────────────────────────────────────

    [Fact]
    public async Task TransformXmlFileIntoObject_ValidFile_ReturnsObjects()
    {
        var xml = "<Transactions><Transaction><Id>1</Id><StoreName>Shop</StoreName></Transaction></Transactions>";
        var path = CreateTempFile(xml, ".xml");

        var result = await FileTransformHelper.TransformXmlFileIntoObject<Transaction>(
            path, "Transaction",
            el => new Transaction
            {
                Id = int.Parse(el.Element("Id")!.Value),
                StoreName = el.Element("StoreName")!.Value
            });

        result.Should().NotBeNull();
        result!.Should().HaveCount(1);
        result[0].StoreName.Should().Be("Shop");
    }

    [Fact]
    public async Task TransformXmlFileIntoObject_FileNotFound_ReturnsNull()
    {
        var result = await FileTransformHelper.TransformXmlFileIntoObject<Transaction>(
            "nonexistent.xml", "Transaction",
            el => new Transaction());
        result.Should().BeNull();
    }

    // ── WriteToJson ───────────────────────────────────────────────────────────

    [Fact]
    public void WriteToJson_WritesValidJsonFile()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "output.json");
        _tempFiles.Add(path);

        var people = new List<Person> { new() { Id = 1, FirstName = "Alice", LastName = "B" } };
        var promotions = new List<Promotion>();
        var transactions = new List<Transaction>();
        var transfers = new List<Transfer> { new() { SenderId = 1, RecipientId = 2, Amount = 10m } };

        FileTransformHelper.WriteToJson(path, people, promotions, transactions, transfers);

        File.Exists(path).Should().BeTrue();
        var json = File.ReadAllText(path);
        using var doc = JsonDocument.Parse(json);
        doc.RootElement.GetProperty("People").GetArrayLength().Should().Be(1);
        doc.RootElement.GetProperty("Transfers").GetArrayLength().Should().Be(1);
    }

    [Fact]
    public void WriteToJson_FiltersOutInvalidTransfers()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "output.json");
        _tempFiles.Add(path);

        var transfers = new List<Transfer>
        {
            new() { SenderId = 1, RecipientId = 2, Amount = 10m },
            new() { SenderId = 0, RecipientId = 3, Amount = 5m }
        };

        FileTransformHelper.WriteToJson(path, [], [], [], transfers);

        var json = File.ReadAllText(path);
        using var doc = JsonDocument.Parse(json);
        doc.RootElement.GetProperty("Transfers").GetArrayLength().Should().Be(1);
    }
}
