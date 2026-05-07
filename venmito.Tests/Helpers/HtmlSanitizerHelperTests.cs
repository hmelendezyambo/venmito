using Ganss.Xss;
using venmito.Atrributes;
using venmito.Helpers;

namespace venmito.Tests.Helpers;

public class HtmlSanitizerHelperTests
{
    private readonly HtmlSanitizerHelper _sut;

    public HtmlSanitizerHelperTests()
    {
        _sut = new HtmlSanitizerHelper(new HtmlSanitizer());
    }

    // ── Sanitize(string) ──────────────────────────────────────────────────────

    [Fact]
    public void Sanitize_PlainString_ReturnsUnchanged()
    {
        _sut.Sanitize("Hello World").Should().Be("Hello World");
    }

    [Fact]
    public void Sanitize_StringWithHtmlScript_StripsScript()
    {
        var result = _sut.Sanitize("<script>alert('xss')</script>Safe");
        result.Should().NotContain("<script>");
        result.Should().Contain("Safe");
    }

    [Fact]
    public void Sanitize_NullOrWhitespaceString_ReturnsSameValue()
    {
        _sut.Sanitize("   ").Should().Be("   ");
        _sut.Sanitize(string.Empty).Should().BeEmpty();
    }

    // ── Sanitize(List<string>) ────────────────────────────────────────────────

    [Fact]
    public void Sanitize_ListOfStrings_ReturnsSanitizedList()
    {
        var input = new List<string> { "Hello", "World" };
        var result = _sut.Sanitize(input);
        result.Should().ContainInOrder("Hello", "World");
    }

    [Fact]
    public void Sanitize_EmptyListOfStrings_ReturnsEmptyList()
    {
        var result = _sut.Sanitize(new List<string>());
        result.Should().BeEmpty();
    }

    [Fact]
    public void Sanitize_NullListOfStrings_ReturnsNull()
    {
        _sut.Sanitize((List<string>)null!).Should().BeNull();
    }

    // ── Sanitize(List<int>) ───────────────────────────────────────────────────

    [Fact]
    public void Sanitize_ListOfInts_ReturnsSameInts()
    {
        var input = new List<int> { 1, 2, 3 };
        var result = _sut.Sanitize(input);
        result.Should().ContainInOrder(1, 2, 3);
    }

    [Fact]
    public void Sanitize_EmptyListOfInts_ReturnsEmptyList()
    {
        var result = _sut.Sanitize(new List<int>());
        result.Should().BeEmpty();
    }

    // ── Sanitize(int) ─────────────────────────────────────────────────────────

    [Fact]
    public void Sanitize_Int_ReturnsSameValue()
    {
        _sut.Sanitize(42).Should().Be(42);
    }

    [Fact]
    public void Sanitize_NegativeInt_ReturnsSameValue()
    {
        _sut.Sanitize(-10).Should().Be(-10);
    }

    // ── Sanitize(decimal) ─────────────────────────────────────────────────────

    [Fact]
    public void Sanitize_Decimal_ReturnsSameValue()
    {
        _sut.Sanitize(19.99m).Should().Be(19.99m);
    }

    // ── Sanitize(bool) ────────────────────────────────────────────────────────

    [Fact]
    public void Sanitize_BoolTrue_ReturnsTrue()
    {
        _sut.Sanitize(true).Should().BeTrue();
    }

    [Fact]
    public void Sanitize_BoolFalse_ReturnsFalse()
    {
        _sut.Sanitize(false).Should().BeFalse();
    }

    // ── Sanitize(TimeSpan) ────────────────────────────────────────────────────

    [Fact]
    public void Sanitize_TimeSpan_ReturnsSameValue()
    {
        var ts = TimeSpan.FromHours(2);
        _sut.Sanitize(ts).Should().Be(ts);
    }

    // ── Sanitize(DateTime) ────────────────────────────────────────────────────

    [Fact]
    public void Sanitize_DateTimeWithConvertToUtcTrue_ReturnsUtcDateTime()
    {
        var local = new DateTime(2023, 6, 15, 12, 0, 0, DateTimeKind.Local);
        var result = _sut.Sanitize(local, convertToUtc: true);
        result.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public void Sanitize_DateTimeWithConvertToUtcFalse_DoesNotConvertToUtc()
    {
        var dt = new DateTime(2023, 6, 15, 12, 0, 0);
        var result = _sut.Sanitize(dt, convertToUtc: false);
        result.Kind.Should().NotBe(DateTimeKind.Utc);
    }

    // ── SanitizeModel ─────────────────────────────────────────────────────────

    private class SanitizableModel
    {
        [Sanitize]
        public string? Name { get; set; }

        [Sanitize]
        public int Count { get; set; }

        [Sanitize]
        public bool Active { get; set; }

        public string? Undecorated { get; set; }
    }

    [Fact]
    public void SanitizeModel_SanitizesDecoratedStringProperty()
    {
        var model = new SanitizableModel { Name = "<script>evil()</script>Safe" };
        var result = _sut.SanitizeModel(model);
        result.Name.Should().NotContain("<script>");
        result.Name.Should().Contain("Safe");
    }

    [Fact]
    public void SanitizeModel_LeavesUndecoratedPropertiesUnchanged()
    {
        var model = new SanitizableModel { Undecorated = "<script>evil</script>" };
        var result = _sut.SanitizeModel(model);
        result.Undecorated.Should().Be("<script>evil</script>");
    }

    [Fact]
    public void SanitizeModel_SanitizesIntProperty()
    {
        var model = new SanitizableModel { Count = 7 };
        var result = _sut.SanitizeModel(model);
        result.Count.Should().Be(7);
    }

    [Fact]
    public void SanitizeModel_SanitizesBoolProperty()
    {
        var model = new SanitizableModel { Active = true };
        var result = _sut.SanitizeModel(model);
        result.Active.Should().BeTrue();
    }

    [Fact]
    public void SanitizeModel_NullPropertyValue_SkipsProperty()
    {
        var model = new SanitizableModel { Name = null };
        var act = () => _sut.SanitizeModel(model);
        act.Should().NotThrow();
    }
}
