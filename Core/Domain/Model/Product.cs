namespace Core.Domain.Model;

public record Product
{
    public required long Id { get; set; }

    public required string Title { get; set; }

    public required string Category { get; set; }

    public required decimal Price { get; set; }

    public required int Quantity { get; set; }

    public required string Description { get; set; }

    public required Image[] Media { get; set; }

    public string[] OriginalUrls
    {
        get
        {
            return [.. Media.Select(m => m.Original)];
        }
    }

    public string[] PreviewUrls
    {
        get
        {
            return [.. Media.Select(m => m.Preview)];
        }
    }

    public bool InStock => Quantity > 0;

    public override string ToString()
    {
        string mediaStr = $"[{string.Join(", ", Media.Select(m => m.ToString()))}]";

        return $"Product "
            + $"{{ Id = {Id},"
            + $" Title = {Title}, "
            + $"Category = {Category}, "
            + $"Price = {Price},"
            + $" Quantity = {Quantity}, "
            + $"InStock = {InStock},"
            + $" Media = {mediaStr} "
            + $"}}";
    }
}
