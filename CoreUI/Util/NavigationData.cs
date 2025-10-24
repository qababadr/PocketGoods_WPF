using System.Windows.Navigation;

namespace CoreUI.Util;

public sealed record class NavigationData<T>(
    T Data,
    NavigationService? NavigationService
);
