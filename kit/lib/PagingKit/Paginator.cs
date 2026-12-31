namespace PagingKit;

/// <summary>Page arithmetic and slicing for in-memory lists. Page numbers start at one.</summary>
public static class Paginator
{
    /// <summary>Calculates how many pages a list of the given length occupies.</summary>
    /// <param name="totalItems">Length of the list; zero or more.</param>
    /// <param name="pageSize">Capacity of one page; at least one.</param>
    /// <returns>The number of pages, or zero for an empty list.</returns>
    public static int PageCount(int totalItems, int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(totalItems, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        return (int)((totalItems + (long)pageSize - 1) / pageSize);
    }

    /// <summary>Copies the entries that belong to one page.</summary>
    /// <typeparam name="T">Entry type.</typeparam>
    /// <param name="items">The complete list.</param>
    /// <param name="pageNumber">Page to read, starting at one.</param>
    /// <param name="pageSize">Capacity of one page; at least one.</param>
    /// <returns>The page contents, or an empty list when the page lies past the end.</returns>
    public static IReadOnlyList<T> Page<T>(IReadOnlyList<T> items, int pageNumber, int pageSize)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        long start = (pageNumber - 1L) * pageSize;
        long end = Math.Min(start + pageSize, items.Count);
        List<T> slice = [];

        for (long index = start; index < end; index++)
        {
            slice.Add(items[(int)index]);
        }

        return slice;
    }

    /// <summary>Builds the position label shown next to paging controls.</summary>
    /// <param name="pageNumber">Current page, starting at one.</param>
    /// <param name="totalItems">Length of the list; zero or more.</param>
    /// <param name="pageSize">Capacity of one page; at least one.</param>
    /// <returns>A label such as "Page 1 of 3".</returns>
    public static string Describe(int pageNumber, int totalItems, int pageSize) =>
        FormattableString.Invariant($"Page {pageNumber} of {PageCount(totalItems, pageSize)}");
}
