using venmito.Classes;
using venmito.Converters;
using YamlDotNet.Serialization;
using static venmito.Enumerations.Enumerations;

namespace venmito.Tests.Converters;

public class PersonYamlConverterTests
{
    private readonly PersonYamlConverter _sut = new();

    [Fact]
    public void Accepts_PersonType_ReturnsTrue()
    {
        _sut.Accepts(typeof(Person)).Should().BeTrue();
    }

    [Fact]
    public void Accepts_OtherType_ReturnsFalse()
    {
        _sut.Accepts(typeof(string)).Should().BeFalse();
        _sut.Accepts(typeof(int)).Should().BeFalse();
    }

    [Fact]
    public void ReadYaml_FullRecord_MapsAllFields()
    {
        var yaml = """
            - id: 1
              name: Jane Smith
              city: "Miami, USA"
              phone: 555-123-4567
              email: jane@example.com
              dob: January 01, 1990
              Android: 1
              Desktop: 1
            """;

        var deserializer = new DeserializerBuilder()
            .WithTypeConverter(_sut)
            .Build();

        var result = deserializer.Deserialize<List<Person>>(yaml);

        result.Should().HaveCount(1);
        var person = result[0];
        person.Id.Should().Be(1);
        person.FirstName.Should().Be("Jane");
        person.LastName.Should().Be("Smith");
        person.City.Should().Be("Miami");
        person.Country.Should().Be("USA");
        person.Email.Should().Be("jane@example.com");
        person.DateOfBirth.Should().Be(new DateTime(1990, 1, 1));
        person.Devices.Should().Contain(Devices.Android);
        person.Devices.Should().Contain(Devices.Desktop);
        person.Devices.Should().NotContain(Devices.iPhone);
    }

    [Fact]
    public void ReadYaml_MissingName_SetsEmptyFirstAndLastName()
    {
        var yaml = """
            - id: 2
              email: nobody@example.com
            """;

        var deserializer = new DeserializerBuilder()
            .WithTypeConverter(_sut)
            .Build();

        var result = deserializer.Deserialize<List<Person>>(yaml);

        result[0].FirstName.Should().BeEmpty();
        result[0].LastName.Should().BeEmpty();
    }

    [Fact]
    public void ReadYaml_InvalidDob_SetsDefaultDateTime()
    {
        var yaml = """
            - id: 3
              name: No Date
              dob: not-a-date
            """;

        var deserializer = new DeserializerBuilder()
            .WithTypeConverter(_sut)
            .Build();

        var result = deserializer.Deserialize<List<Person>>(yaml);

        result[0].DateOfBirth.Should().Be(default(DateTime));
    }

    [Fact]
    public void WriteYaml_ThrowsNotImplementedException()
    {
        var act = () => (_sut as IYamlTypeConverter).WriteYaml(null!, null, typeof(Person), null!);
        act.Should().Throw<NotImplementedException>();
    }
}
