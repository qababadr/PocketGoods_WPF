namespace Core.Domain.Model;

public record AppSettings
{
    public required bool IsDarkMode { get; set; }
    public required string LatestRoute { get; set; }
    public static AppSettings Default => new()
    {
        IsDarkMode = false,
        LatestRoute = "home_screen",
    };
}
