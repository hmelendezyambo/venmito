using System.Text;
using System.Text.Json;
using venmito.Converters;

namespace venmito.Tests.Converters;

public class StringToDateTimeConverterTests
{
    private readonly StringToDateTimeConverter _sut = new();
    private readonly JsonSerializerOptions _options = new();

    private static Utf8JsonReader MakeReader(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var reader = new Utf8JsonReader(bytes);
        reader.Read();
        return reader;
    }

    [Fact]
    public void Read_ValidDateString_ReturnsParsedDate()
    {
        var reader = MakeReader("\"12/25/2023\"");
        var result = _sut.Read(ref reader, typeof(DateTime), _options);
        result.Should().Be(new DateTime(2023, 12, 25));
    }

    [Fact]
    public void Read_InvalidDateFormat_ThrowsJsonException()
    {
        var reader = MakeReader("\"2023-12-25\"");
        Exception? caught = null;
        try { _sut.Read(ref reader, typeof(DateTime), _options); }
        catch (JsonException ex) { caught = ex; }
        caught.Should().NotBeNull().And.BeOfType<JsonException>();
    }

    [Fact]
    public void Read_NonsenseDateString_ThrowsJsonException()
    {
        var reader = MakeReader("\"not-a-date\"");
        Exception? caught = null;
        try { _sut.Read(ref reader, typeof(DateTime), _options); }
        catch (JsonException ex) { caught = ex; }
        caught.Should().NotBeNull().And.BeOfType<JsonException>();
    }

    [Fact]
    public void Write_FormatsDateCorrectly()
    {
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);
        _sut.Write(writer, new DateTime(2023, 12, 25), _options);
        writer.Flush();
        var json = Encoding.UTF8.GetString(stream.ToArray());
        json.Should().Be("\"12/25/2023\"");
    }
}
