namespace Helsi.Shared;

public sealed class PagedResult<T>(IReadOnlyList<T> items, long total, int page, int size)
{
    public IReadOnlyList<T> Items { get; } = items;
    public long Total { get; } = total;
    public int Page { get; } = page;
    public int Size { get; } = size;
}