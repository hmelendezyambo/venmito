using System.Text;
using System.Text.Json;
using venmito.Converters;

namespace venmito.Tests.Converters;

public class StringToIntConverterTests
{
    private readonly StringToIntConverter _sut = new();
    private readonly JsonSerializerOptions _options = new();

    private static Utf8JsonReader MakeReader(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var reader = new Utf8JsonReader(bytes);
        reader.Read();
        return reader;
    }

    [Fact]
    public void Read_StringToken_ParsesInt()
    {
        var reader = MakeReader("\"42\"");
        var result = _sut.Read(ref reader, typeof(int), _options);
        result.Should().Be(42);
    }

    [Fact]
    public void Read_NumberToken_ReturnsInt()
    {
        var reader = MakeReader("99");
        var result = _sut.Read(ref reader, typeof(int), _options);
        result.Should().Be(99);
    }

    [Fact]
    public void Read_StringWithInvalidInt_ThrowsFormatException()
    {
        var reader = MakeReader("\"not-a-number\"");
        Exception? caught = null;
        try { _sut.Read(ref reader, typeof(int), _options); }
        catch (Exception ex) { caught = ex; }
        caught.Should().NotBeNull();
    }

    [Fact]
    public void Write_WritesNumberValue()
    {
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);
        _sut.Write(writer, 7, _options);
        writer.Flush();
        var json = Encoding.UTF8.GetString(stream.ToArray());
        json.Should().Be("7");
    }
}
