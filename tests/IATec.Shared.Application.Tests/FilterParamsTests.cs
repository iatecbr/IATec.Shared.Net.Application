using Xunit;
using IATec.Shared.Application.Wrappers;

namespace IATec.Shared.Application.Tests;

public sealed class FilterParamsTests
{
    [Fact]
    public void Defaults_match_the_v3_contract()
    {
        var filter = new TestFilterParams();

        Assert.Equal(0, filter.Page);
        Assert.Equal(20, filter.Limit);
        Assert.Equal("Id", filter.OrderBy);
        Assert.Equal("asc", filter.OrderDirection);
    }

    private sealed class TestFilterParams : FilterParams;
}
