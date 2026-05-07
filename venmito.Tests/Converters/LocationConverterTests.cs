using System.Text;
using System.Text.Json;
using venmito.Converters;

namespace venmito.Tests.Converters;

public class LocationConverterTests
{
    private readonly LocationConverter _sut = new();
    private readonly JsonSerializerOptions _options = new();

    private static Utf8JsonReader MakeReader(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var reader = new Utf8JsonReader(bytes);
        reader.Read();
        return reader;
    }

    [Fact]
    public void Read_ValidCityAndCountry_ReturnsTuple()
    {
        var reader = MakeReader("{\"City\":\"Miami\",\"Country\":\"USA\"}");
        var result = _sut.Read(ref reader, typeof((string, string)), _options);
        result.City.Should().Be("Miami");
        result.Country.Should().Be("USA");
    }

    [Fact]
    public void Read_MissingCityProperty_ReturnsEmptyCity()
    {
        var reader = MakeReader("{\"Country\":\"USA\"}");
        var result = _sut.Read(ref reader, typeof((string, string)), _options);
        result.City.Should().BeEmpty();
        result.Country.Should().Be("USA");
    }

    [Fact]
    public void Read_MissingCountryProperty_ReturnsEmptyCountry()
    {
        var reader = MakeReader("{\"City\":\"Miami\"}");
        var result = _sut.Read(ref reader, typeof((string, string)), _options);
        result.City.Should().Be("Miami");
        result.Country.Should().BeEmpty();
    }

    [Fact]
    public void Read_EmptyObject_ReturnsBothEmpty()
    {
        var reader = MakeReader("{}");
        var result = _sut.Read(ref reader, typeof((string, string)), _options);
        result.City.Should().BeEmpty();
        result.Country.Should().BeEmpty();
    }

    [Fact]
    public void Write_SerializesTuple()
    {
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);
        _sut.Write(writer, ("Miami", "USA"), _options);
        writer.Flush();
        var json = Encoding.UTF8.GetString(stream.ToArray());
        json.Should().Contain("\"City\":\"Miami\"");
        json.Should().Contain("\"Country\":\"USA\"");
    }
}
