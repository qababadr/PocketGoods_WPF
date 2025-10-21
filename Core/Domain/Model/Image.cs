namespace Core.Domain.Model;

public record Image
{
    public required string UUID { get; set; }
    public required string Filename { get; set; }
    public required string Preview { get; set; }
    public required string Original { get; set; }

    public override string ToString()
    {
        return $"Image {{ Filename = {Filename}, Preview = {Preview}, Original = {Original} }}";
    }
}
