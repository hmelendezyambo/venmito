using venmito.Classes;

namespace venmito.Tests.Classes;

public class PersonTests
{
    [Fact]
    public void FullName_CombinesFirstAndLastName()
    {
        var person = new Person { FirstName = "John", LastName = "Doe" };
        person.FullName.Should().Be("John Doe");
    }

    [Fact]
    public void FullName_WhenFirstNameEmpty_ReturnsSpacePrefixedLastName()
    {
        var person = new Person { FirstName = string.Empty, LastName = "Doe" };
        person.FullName.Should().Be(" Doe");
    }

    [Fact]
    public void City_ReturnsLocationCity()
    {
        var person = new Person { Location = ("Miami", "USA") };
        person.City.Should().Be("Miami");
    }

    [Fact]
    public void Country_ReturnsLocationCountry()
    {
        var person = new Person { Location = ("Miami", "USA") };
        person.Country.Should().Be("USA");
    }

    [Fact]
    public void City_WhenLocationEmpty_ReturnsEmptyString()
    {
        var person = new Person { Location = (string.Empty, string.Empty) };
        person.City.Should().BeEmpty();
    }
}
