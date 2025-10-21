namespace Core.Domain.Model.Pagination;

public record PaginationResponse<T>
{
    public required List<T> Data { get; set; }
    public required string FirstLink { get; set; }
    public required string LastLink { get; set; }
    public required int CurrentPage { get; set; }
    public required int From { get; set; }
    public required int LastPage { get; set; }
    public required string Path { get; set; }
    public required int PerPage { get; set; }
    public required int To { get; set; }
    public required int Total { get; set; }
    public string? NextLink { get; set; }
    public string? PrevLink { get; set; }

    public static PaginationResponse<T> Empty => new()
    {
        Data = [],
        FirstLink = "",
        LastLink = "",
        CurrentPage = 1,
        From = 1,
        LastPage = 1,
        Path = "",
        PerPage = 1,
        To = 1,
        Total = 1,
        NextLink = null,
        PrevLink = null,
    };

    public override string ToString()
    {
        return $"({Data}, {FirstLink}, {LastLink}, "
            + $"{CurrentPage}, {From}, {LastPage}, {LastLink}, {Path}, "
            + $"{PerPage}, {To},{Total}, {NextLink}, {PrevLink})";
    }
}
