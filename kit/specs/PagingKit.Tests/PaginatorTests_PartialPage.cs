using PagingKit;
using Xunit;

namespace PagingKit.Tests;

public class PaginatorTests_PartialPage
{
    [Fact]
    public void PageCount_ReturnsCeilingForPartialLastPage()
    {
        var result = Paginator.PageCount(10, 3);

        Assert.Equal(4, result);
    }

    [Fact]
    public void Describe_ReflectsCorrectPageCountForPartialLastPage()
    {
        var result = Paginator.Describe(4, 10, 3);

        Assert.Equal("Page 4 of 4", result);
    }
}
