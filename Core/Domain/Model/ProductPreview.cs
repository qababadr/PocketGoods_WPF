namespace Core.Domain.Model;

public record ProductPreview
{
    public required long Id { get; set; }

    public required string Title { get; set; }

    public required string Category { get; set; }

    public required decimal Price { get; set; }

    public string? Thumbnail { get; set; }

    public override string ToString()
    {
        return Title;
    }
}
