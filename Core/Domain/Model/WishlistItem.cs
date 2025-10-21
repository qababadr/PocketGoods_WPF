namespace Core.Domain.Model;

public record WishlistItem
{
    public required long Id { get; set; }

    public required long ProductId { get; set; }

    public Product? ProductDetail { get; set; }

    public override string ToString()
    {
        return $"WishlistItem {{ Id = {Id}, ProductId = {ProductId}, ProductDetail = {ProductDetail} }}";
    }
}
