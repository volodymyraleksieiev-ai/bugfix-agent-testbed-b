using PagingKit;
using Xunit;

namespace PagingKit.Tests;

public class PaginatorPageCountRegressionTests
{
    [Fact]
    public void PageCount_ReturnsExtraPageForPartialRemainder()
    {
        Assert.Equal(4, Paginator.PageCount(10, 3));
    }

    [Fact]
    public void PageCount_ExactMultipleDoesNotAddExtraPage()
    {
        // Boundary check: with the naive ceiling formula (totalItems + pageSize) / pageSize,
        // an exact multiple like 9 items at 3 per page would wrongly compute (9 + 3) / 3 = 4
        // instead of the correct 3 pages. The correct formula (totalItems + pageSize - 1) / pageSize
        // gives (9 + 2) / 3 = 3, which matches the contract.
        Assert.Equal(3, Paginator.PageCount(9, 3));
    }

    [Fact]
    public void Describe_ReportsCorrectPageCountForPartialRemainder()
    {
        Assert.Equal("Page 4 of 4", Paginator.Describe(4, 10, 3));
    }
}
