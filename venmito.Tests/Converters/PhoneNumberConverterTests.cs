using System.Text;
using System.Text.Json;
using venmito.Converters;

namespace venmito.Tests.Converters;

public class PhoneNumberConverterTests
{
    private readonly PhoneNumberConverter _sut = new();
    private readonly JsonSerializerOptions _options = new();

    private static Utf8JsonReader MakeReader(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var reader = new Utf8JsonReader(bytes);
        reader.Read();
        return reader;
    }

    [Fact]
    public void Read_PhoneWithDashes_ReturnsCleanedNumber()
    {
        var reader = MakeReader("\"555-123-4567\"");
        var result = _sut.Read(ref reader, typeof(string), _options);
        result.Should().Be("5551234567");
    }

    [Fact]
    public void Read_AlreadyCleanTenDigits_ReturnsSame()
    {
        var reader = MakeReader("\"5551234567\"");
        var result = _sut.Read(ref reader, typeof(string), _options);
        result.Should().Be("5551234567");
    }

    [Fact]
    public void Read_InvalidPhoneNumber_ReturnsEmpty()
    {
        var reader = MakeReader("\"123\"");
        var result = _sut.Read(ref reader, typeof(string), _options);
        result.Should().BeEmpty();
    }

    [Fact]
    public void Write_WritesStringValue()
    {
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);
        _sut.Write(writer, "5551234567", _options);
        writer.Flush();
        var json = Encoding.UTF8.GetString(stream.ToArray());
        json.Should().Be("\"5551234567\"");
    }
}
