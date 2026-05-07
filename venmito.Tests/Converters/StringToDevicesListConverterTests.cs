using System.Text;
using System.Text.Json;
using venmito.Converters;
using static venmito.Enumerations.Enumerations;

namespace venmito.Tests.Converters;

public class StringToDevicesListConverterTests
{
    private readonly StringToDevicesListConverter _sut = new();
    private readonly JsonSerializerOptions _options = new();

    private static Utf8JsonReader MakeReader(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var reader = new Utf8JsonReader(bytes);
        reader.Read();
        return reader;
    }

    [Fact]
    public void Read_ArrayWithKnownDevices_ReturnsDevices()
    {
        var reader = MakeReader("[\"Android\",\"Iphone\",\"Desktop\"]");
        var result = _sut.Read(ref reader, typeof(List<Devices>), _options);
        result.Should().Contain(Devices.Android);
        result.Should().Contain(Devices.iPhone);
        result.Should().Contain(Devices.Desktop);
    }

    [Fact]
    public void Read_EmptyArray_ReturnsEmptyList()
    {
        var reader = MakeReader("[]");
        var result = _sut.Read(ref reader, typeof(List<Devices>), _options);
        result.Should().BeEmpty();
    }

    [Fact]
    public void Read_ArrayWithUnknownDevice_SkipsUnknown()
    {
        var reader = MakeReader("[\"Android\",\"UnknownDevice\"]");
        var result = _sut.Read(ref reader, typeof(List<Devices>), _options);
        result.Should().ContainSingle().Which.Should().Be(Devices.Android);
    }

    [Fact]
    public void Read_NotAnArray_ThrowsJsonException()
    {
        var reader = MakeReader("\"Android\"");
        Exception? caught = null;
        try { _sut.Read(ref reader, typeof(List<Devices>), _options); }
        catch (JsonException ex) { caught = ex; }
        caught.Should().NotBeNull().And.BeOfType<JsonException>();
    }

    [Fact]
    public void Write_SerializesDeviceList()
    {
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);
        _sut.Write(writer, [Devices.Android, Devices.Desktop], _options);
        writer.Flush();
        var json = Encoding.UTF8.GetString(stream.ToArray());
        json.Should().Contain("Android");
        json.Should().Contain("Desktop");
    }
}
