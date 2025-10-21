using System.Net;

namespace Core.Util.Api;

public class ApiException : Exception
{
    public HttpStatusCode? StatusCode { get; set; }

    public ApiException(
        string message,
        Exception? innerException,
        HttpStatusCode? statusCode = null
    ) : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public ApiException(string message, HttpStatusCode statusCode)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public ApiException(string message) : base(message) { }

    public ApiException(HttpStatusCode statusCode)
    {
        StatusCode = statusCode;
    }
}
