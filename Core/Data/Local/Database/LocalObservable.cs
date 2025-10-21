using System.Collections.Specialized;
using System.Reactive.Linq;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Core.Data.Local.Database;

public class LocalObservable<T>(LocalView<T> localCollection)
    where T : class
{
    private readonly LocalView<T> localCollection = localCollection;
    private IObserver<IReadOnlyList<T>>? currentObserver;

    public IObservable<IReadOnlyList<T>> AsObservable()
    {
        return Observable.Create<IReadOnlyList<T>>(observer =>
        {
            currentObserver = observer;

            NotifyCollectionChangedEventHandler handler = (_, __) =>
            {
                EmitSnapshot();
            };

            localCollection.CollectionChanged += handler;

            EmitSnapshot();

            return () =>
            {
                localCollection.CollectionChanged -= handler;
                currentObserver = null;
            };
        });
    }

    public void EmitSnapshot()
    {
        try
        {
            var snapshot = localCollection.ToList();

            currentObserver?.OnNext(snapshot);
        }
        catch (Exception ex)
        {
            currentObserver?.OnError(ex);
        }
    }
}
