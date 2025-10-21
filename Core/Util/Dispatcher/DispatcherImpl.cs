using System.Windows;

namespace Core.Util.Dispatcher;

public class DispatcherImpl : IDispatcher
{
    public void Invoke(Action action)
    {
        Application
            .Current
            .Dispatcher
            .Invoke(action);
    }

    public void InvokeAsync(Action action)
    {
        Application
            .Current
            .Dispatcher
            .InvokeAsync(action);
    }
}
