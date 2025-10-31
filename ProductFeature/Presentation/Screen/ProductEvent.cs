namespace ProductFeature.Presentation.Screen;

public abstract record ProductEvent;
public sealed record GetProducts(int Page) : ProductEvent;
public sealed record LoadProduct(
    long ProductId,
    Action<Exception?> OnError
) : ProductEvent;
public sealed record SearchProducts(int Page) : ProductEvent;
public sealed record ClearSearch : ProductEvent;
public sealed record ResetBreadcrumbNavigation : ProductEvent;
public sealed record SetCurrentBreadcrumbNavigation(
    string CurrentDestination
) : ProductEvent;