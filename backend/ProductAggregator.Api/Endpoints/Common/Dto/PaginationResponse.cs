namespace ProductAggregator.Api.Endpoints.Common.Dto;

public class PaginationResponse<T>
{
    public int Page { get; init; }
    public int TotalPages { get; init; }
    public int TotalItems { get; init; }
    public int? NextPage => Page < TotalPages ? Page + 1 : null;
    public int? PreviousPage => Page > 1 ? Page - 1 : null;
    public IEnumerable<T> Items { get; init; } = null!;
}
