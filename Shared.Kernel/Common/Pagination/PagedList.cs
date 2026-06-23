namespace Shared.Kernel.Common.Pagination;

public class PagedList<TItem>
{
    public List<TItem> Items { get; }
    public PagingDetails Details { get; }

    public PagedList(PagingDetails details, List<TItem> items)
    {
        Details = details;
        Items = items;
    }

   
}
