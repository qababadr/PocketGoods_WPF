using System.Net.Http;

namespace Core.Util.Mock;

public class MockHttpMessageHandler : HttpMessageHandler
{
    public required Func<HttpRequestMessage,
        CancellationToken, Task<HttpResponseMessage>> HandlerFunc;

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        return HandlerFunc.Invoke(request, cancellationToken);
    }
}
