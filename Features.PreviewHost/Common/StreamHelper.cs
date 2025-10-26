using Core.Util.Api;
using System.Reactive.Disposables;
using System.Reactive.Linq;

namespace Features.PreviewHost.Common;

public class StreamHelper<T>
{
    public static IObservable<Resource<T>> Stream(T data, int delay = 1500)
    {
        return Observable.Create<Resource<T>>(observer =>
        {
            CancellationTokenSource cancellationToken = new();

            Task.Run(
                async () =>
                {
                    observer.OnNext(new Resource<T>.Loading());

                    await Task.Delay(delay);

                    observer.OnNext(new Resource<T>.Success(data: data));

                    observer.OnCompleted();
                },
                cancellationToken.Token
            );

            return Disposable.Create(() =>
            {
                cancellationToken.Cancel();
            });
        });
    }
}
