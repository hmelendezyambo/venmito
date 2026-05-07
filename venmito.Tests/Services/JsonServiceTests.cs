using venmito.Services;

namespace venmito.Tests.Services;

public class JsonServiceTests
{
    private readonly JsonService _sut = new();

    [Fact]
    public void GetPeople_WhenDataFileAbsent_ThrowsFileNotFoundException()
    {
        var act = () => _sut.GetPeople();
        act.Should().Throw<FileNotFoundException>();
    }

    [Fact]
    public void GetPromotions_WhenDataFileAbsent_ThrowsFileNotFoundException()
    {
        var act = () => _sut.GetPromotions();
        act.Should().Throw<FileNotFoundException>();
    }

    [Fact]
    public void GetTransactions_WhenDataFileAbsent_ThrowsFileNotFoundException()
    {
        var act = () => _sut.GetTransactions();
        act.Should().Throw<FileNotFoundException>();
    }

    [Fact]
    public void GetTransfers_WhenDataFileAbsent_ThrowsFileNotFoundException()
    {
        var act = () => _sut.GetTransfers();
        act.Should().Throw<FileNotFoundException>();
    }
}
