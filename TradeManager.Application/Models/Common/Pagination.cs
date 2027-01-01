namespace TradeManager.Application.Models.Common;

public sealed record Pagination<T>(int PageIndex, int PageSize, int Count, IReadOnlyList<T> Data);

public abstract class PagingParams
{
    private const int MaxPageSize = 50;
    private const int DefaultPageSize = 5;
    private int _pageSize = DefaultPageSize;
    private int _pageIndex = 1;

    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = value > 0 ? value : 1;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value > 0 ? value : DefaultPageSize;
    }

    public string? Search { get; set; }
    public string? Sort { get; set; }
}
