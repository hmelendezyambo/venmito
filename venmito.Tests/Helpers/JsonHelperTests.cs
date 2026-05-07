using venmito.Helpers;

namespace venmito.Tests.Helpers;

public class JsonHelperTests
{
    // ── ReadNode ──────────────────────────────────────────────────────────────

    [Fact]
    public void ReadNode_FileNotFound_ThrowsFileNotFoundException()
    {
        // The path resolves relative to AppContext.BaseDirectory; no real file exists in tests.
        var act = () => venmito.Helpers.JsonHelper.ReadNode<object>("People");
        act.Should().Throw<FileNotFoundException>();
    }

    // ── ReadAll ───────────────────────────────────────────────────────────────

    [Fact]
    public void ReadAll_FileNotFound_ThrowsFileNotFoundException()
    {
        var act = () => venmito.Helpers.JsonHelper.ReadAll();
        act.Should().Throw<FileNotFoundException>();
    }
}
