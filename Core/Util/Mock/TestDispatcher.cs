using Core.Util.Dispatcher;

namespace Core.Util.Mock;

public class TestDispatcher : IDispatcher
{
    public void Invoke(Action action)
    {
        action();
    }

    public void InvokeAsync(Action action)
    {
        action();
    }
}
