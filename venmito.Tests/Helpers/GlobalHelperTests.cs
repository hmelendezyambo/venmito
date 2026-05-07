using venmito.Helpers;

namespace venmito.Tests.Helpers;

public class GlobalHelperTests
{
    // ── CleanPhoneNumber ──────────────────────────────────────────────────────

    [Fact]
    public void CleanPhoneNumber_ValidTenDigits_ReturnsSameDigits()
    {
        GlobalHelper.CleanPhoneNumber("5551234567").Should().Be("5551234567");
    }

    [Fact]
    public void CleanPhoneNumber_WithDashes_ReturnsDigitsOnly()
    {
        GlobalHelper.CleanPhoneNumber("555-123-4567").Should().Be("5551234567");
    }

    [Fact]
    public void CleanPhoneNumber_WithParenthesesAndSpaces_ReturnsDigitsOnly()
    {
        GlobalHelper.CleanPhoneNumber("(555) 123-4567").Should().Be("5551234567");
    }

    [Fact]
    public void CleanPhoneNumber_WithCountryCode11Digits_ReturnsEmpty()
    {
        GlobalHelper.CleanPhoneNumber("15551234567").Should().BeEmpty();
    }

    [Fact]
    public void CleanPhoneNumber_NineDigits_ReturnsEmpty()
    {
        GlobalHelper.CleanPhoneNumber("555123456").Should().BeEmpty();
    }

    [Fact]
    public void CleanPhoneNumber_NullInput_ReturnsEmpty()
    {
        GlobalHelper.CleanPhoneNumber(null).Should().BeEmpty();
    }

    [Fact]
    public void CleanPhoneNumber_WhitespaceInput_ReturnsEmpty()
    {
        GlobalHelper.CleanPhoneNumber("   ").Should().BeEmpty();
    }

    [Fact]
    public void CleanPhoneNumber_EmptyString_ReturnsEmpty()
    {
        GlobalHelper.CleanPhoneNumber(string.Empty).Should().BeEmpty();
    }

    [Fact]
    public void CleanPhoneNumber_LettersOnly_ReturnsEmpty()
    {
        GlobalHelper.CleanPhoneNumber("abcdefghij").Should().BeEmpty();
    }

    // ── FormatPhoneNumber ─────────────────────────────────────────────────────

    [Fact]
    public void FormatPhoneNumber_ValidTenDigits_ReturnsFormattedNumber()
    {
        GlobalHelper.FormatPhoneNumber("5551234567").Should().Be("(555) 123-4567");
    }

    [Fact]
    public void FormatPhoneNumber_WithDashes_ReturnsFormattedNumber()
    {
        GlobalHelper.FormatPhoneNumber("555-123-4567").Should().Be("(555) 123-4567");
    }

    [Fact]
    public void FormatPhoneNumber_NullInput_ReturnsEmpty()
    {
        GlobalHelper.FormatPhoneNumber(null).Should().BeEmpty();
    }

    [Fact]
    public void FormatPhoneNumber_TooShortNumber_ReturnsEmpty()
    {
        GlobalHelper.FormatPhoneNumber("12345").Should().BeEmpty();
    }

    [Fact]
    public void FormatPhoneNumber_EmptyString_ReturnsEmpty()
    {
        GlobalHelper.FormatPhoneNumber(string.Empty).Should().BeEmpty();
    }
}
