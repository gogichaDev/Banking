namespace Shared.Kernel.Common.Pagination;

public class CursorPagedList<TItem, TCursor>
{
    public int PageSize { get; private set; }
    public TCursor? NextCursor { get; private set; }
    public bool HasNextPage { get; private set; }
    public List<TItem> Items { get; private set; }

    public CursorPagedList(List<TItem> items, bool hasNextPage, TCursor? nextCursor, int pageSize)
    {
        Items = items;
        HasNextPage = hasNextPage;
        NextCursor = nextCursor;
        PageSize = pageSize;
    }

}
