namespace Core.Util.Dispatcher;

public interface IDispatcher
{
    void Invoke(Action action);
    void InvokeAsync(Action action);
}
