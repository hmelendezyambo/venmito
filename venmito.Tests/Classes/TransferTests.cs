using venmito.Classes;

namespace venmito.Tests.Classes;

public class TransferTests
{
    [Fact]
    public void IsTransferValid_WhenSenderIdIsNonZero_ReturnsTrue()
    {
        var transfer = new Transfer { SenderId = 5, RecipientId = 10, Amount = 100m };
        transfer.IsTransferValid.Should().BeTrue();
    }

    [Fact]
    public void IsTransferValid_WhenSenderIdIsZero_ReturnsFalse()
    {
        var transfer = new Transfer { SenderId = 0, RecipientId = 10, Amount = 100m };
        transfer.IsTransferValid.Should().BeFalse();
    }

    [Fact]
    public void IsTransferValid_DefaultTransfer_ReturnsFalse()
    {
        var transfer = new Transfer();
        transfer.IsTransferValid.Should().BeFalse();
    }
}
