namespace Core.Domain.Model.Pagination;

public record SearchPaginationResponse<T>
{
    public required List<T> Data { get; set; }
    public required int LastPage { get; set; }
}
