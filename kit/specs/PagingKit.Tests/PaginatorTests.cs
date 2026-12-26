using Xunit;

namespace PagingKit.Tests;

public class PaginatorTests
{
    private static readonly string[] Letters = ["a", "b", "c", "d", "e"];

    [Theory]
    [InlineData(0, 4, 0)]
    [InlineData(4, 4, 1)]
    [InlineData(12, 4, 3)]
    [InlineData(5, 1, 5)]
    public void PageCount_counts_full_pages(int totalItems, int pageSize, int expected)
    {
        Assert.Equal(expected, Paginator.PageCount(totalItems, pageSize));
    }

    [Theory]
    [InlineData(-1, 4)]
    [InlineData(4, 0)]
    public void PageCount_rejects_invalid_arguments(int totalItems, int pageSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Paginator.PageCount(totalItems, pageSize));
    }

    [Fact]
    public void Page_returns_the_requested_slice()
    {
        Assert.Equal(["c", "d"], Paginator.Page(Letters, 2, 2));
    }

    [Fact]
    public void Page_returns_the_remainder_on_the_last_page()
    {
        Assert.Equal(["e"], Paginator.Page(Letters, 3, 2));
    }

    [Fact]
    public void Page_is_empty_past_the_end()
    {
        Assert.Empty(Paginator.Page(Letters, 4, 2));
    }

    [Fact]
    public void Describe_names_the_current_and_final_page()
    {
        Assert.Equal("Page 2 of 3", Paginator.Describe(2, 12, 4));
    }
}
