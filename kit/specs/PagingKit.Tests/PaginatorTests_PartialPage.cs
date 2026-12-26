using Xunit;

namespace PagingKit.Tests;

public class PaginatorTests_PartialPage
{
    [Fact]
    public void PageCount_counts_a_trailing_partial_page()
    {
        Assert.Equal(4, Paginator.PageCount(10, 3));
    }

    [Fact]
    public void Describe_names_the_final_partial_page()
    {
        Assert.Equal("Page 4 of 4", Paginator.Describe(4, 10, 3));
    }
}
