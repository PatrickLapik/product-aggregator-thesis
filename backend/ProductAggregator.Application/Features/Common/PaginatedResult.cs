namespace ProductAggregator.Application.Features.Common;

public class PaginatedResult<T>
{
    public IList<T> Items { get; set; } = null!;
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public int Page { get; set; }
    public int Limit { get; set; }
}

public class PaginatedResult
{
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
}
