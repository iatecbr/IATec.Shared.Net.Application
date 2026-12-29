using Xunit;
using IATec.Shared.Application.Wrappers;

namespace IATec.Shared.Application.Tests;

public sealed class PageTests
{
    [Fact]
    public void Set_preserves_length_and_rows()
    {
        var rows = new[] { "first", "second" };

        var page = Page<string>.Set(5, rows);

        Assert.Equal(5, page.Length);
        Assert.Equal(rows, page.Rows);
        Assert.NotNull(page.Rows);
    }

    [Fact]
    public void New_page_has_non_null_empty_rows()
    {
        var page = new Page<int>();

        Assert.NotNull(page.Rows);
        Assert.Empty(page.Rows);
    }
}
