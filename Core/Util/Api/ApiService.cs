using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace Core.Util.Api;

public class ApiService(HttpClient httpClient, string? baseUrl = null)
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string? _baseUrl = baseUrl;
    private readonly JsonSerializerOptions jsonSerializerOptions
        = new(JsonSerializerDefaults.Web);

    public async Task<T> Get<T>(
        string url,
        CancellationToken? cancellationToken = default,
        Dictionary<string, string>? headers = null
    )
    {
        try
        {
            var request = new HttpRequestMessage(
                HttpMethod.Get,
                BuildUrl(url)
            );

            request.Headers.Add("Accept", "application/json");

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            HttpResponseMessage response;

            if (cancellationToken == null)
            {
                response = await _httpClient
                    .SendAsync(request)
                    .ConfigureAwait(false);
            }
            else
            {
                response = await _httpClient
                    .SendAsync(request, (CancellationToken)cancellationToken)
                    .ConfigureAwait(false);
            }

            using Stream? responseStream = await response
                .Content
                .ReadAsStreamAsync()
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            ApiResponse<T>? apiResponse;

            if (cancellationToken == null)
            {
                apiResponse = await JsonSerializer
                    .DeserializeAsync<ApiResponse<T>>(
                    responseStream,
                    jsonSerializerOptions
                ).ConfigureAwait(false);
            }
            else
            {
                apiResponse = await JsonSerializer
                    .DeserializeAsync<ApiResponse<T>>(
                    responseStream,
                    jsonSerializerOptions,
                    (CancellationToken)cancellationToken
                ).ConfigureAwait(false);
            }

            if (apiResponse != null)
            {
                return apiResponse.Data;
            }

            throw new ApiException(
                "Error reading the stream",
                new JsonException()
            );
        }

        catch (Exception ex)
        {

            throw HandleException(ex, cancellationToken);
        }
    }

    public async Task<T> RawGet<T>(
        string url,
        CancellationToken? cancellationToken = default,
        Dictionary<string, string>? headers = null
    )
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, BuildUrl(url));
            request.Headers.Add("Accept", "application/json");

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            HttpResponseMessage response;

            if (cancellationToken == null)
            {
                response = await _httpClient.SendAsync(request).ConfigureAwait(false);
            }
            else
            {
                response = await _httpClient
                    .SendAsync(request, (CancellationToken)cancellationToken)
                    .ConfigureAwait(false);
            }

            using Stream? responseStream = await response
                .Content.ReadAsStreamAsync()
                .ConfigureAwait(false);

            T? apiResponse;

            response.EnsureSuccessStatusCode();

            if (cancellationToken == null)
            {
                apiResponse = await JsonSerializer
                    .DeserializeAsync<T>(responseStream, jsonSerializerOptions)
                    .ConfigureAwait(false);
            }
            else
            {
                apiResponse = await JsonSerializer
                    .DeserializeAsync<T>(
                        responseStream,
                        jsonSerializerOptions,
                        cancellationToken: (CancellationToken)cancellationToken
                    )
                    .ConfigureAwait(false);
            }

            return apiResponse ?? throw new ApiException(
                "Error reading the stream",
                new JsonException()
            );
        }

        catch (Exception ex)
        {
            throw HandleException(ex, cancellationToken);
        }
    }

    public async Task<T> Post<T>(
        string url,
        object? data = null,
        CancellationToken? cancellationToken = default,
        Dictionary<string, string>? headers = null
    )
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, BuildUrl(url))
            {
                Content = JsonContent.Create(data)
            };

            request.Headers.Add("Accept", "application/json");

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            var response = cancellationToken == null
                ? await _httpClient.SendAsync(request).ConfigureAwait(false)
                : await _httpClient.SendAsync(
                    request,
                    (CancellationToken)cancellationToken)
                .ConfigureAwait(false);

            using var responseStream = await response
                .Content
                .ReadAsStreamAsync()
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            var apiResponse = cancellationToken == null
                ? await JsonSerializer
                .DeserializeAsync<ApiResponse<T>>(
                    responseStream,
                    jsonSerializerOptions)
                .ConfigureAwait(false)
                : await JsonSerializer
                .DeserializeAsync<ApiResponse<T>>(
                    responseStream,
                    jsonSerializerOptions,
                    (CancellationToken)cancellationToken)
                .ConfigureAwait(false);

            return apiResponse.Data ?? throw new ApiException(
                "Error reading the stream",
                new JsonException()
            );
        }

        catch (Exception ex)
        {

            throw HandleException(ex, cancellationToken);
        }
    }

    public async Task<T> RawPost<T>(
        string url,
        object? data = null,
        CancellationToken? cancellationToken = default,
        Dictionary<string, string>? headers = null
    )
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, BuildUrl(url))
            {
                Content = JsonContent.Create(data)
            };
            request.Headers.Add("Accept", "application/json");

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            var response = cancellationToken == null
                ? await _httpClient.SendAsync(request).ConfigureAwait(false)
                : await _httpClient.SendAsync(request, (CancellationToken)cancellationToken).ConfigureAwait(false);

            using var responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var apiResponse = cancellationToken == null
                ? await JsonSerializer.DeserializeAsync<T>(responseStream, jsonSerializerOptions).ConfigureAwait(false)
                : await JsonSerializer.DeserializeAsync<T>(responseStream, jsonSerializerOptions, (CancellationToken)cancellationToken).ConfigureAwait(false);

            return apiResponse ?? throw new ApiException("Error reading the stream", new JsonException());
        }
        catch (Exception ex)
        {
            throw HandleException(ex, cancellationToken);
        }
    }

    public async Task<T> Put<T>(
        string url,
        object data,
        CancellationToken? cancellationToken = default,
        Dictionary<string, string>? headers = null
    )
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Put, BuildUrl(url))
            {
                Content = JsonContent.Create(data)
            };
            request.Headers.Add("Accept", "application/json");

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            var response = cancellationToken == null
                ? await _httpClient.SendAsync(request).ConfigureAwait(false)
                : await _httpClient.SendAsync(request, (CancellationToken)cancellationToken).ConfigureAwait(false);

            using var responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var apiResponse = cancellationToken == null
                ? await JsonSerializer.DeserializeAsync<ApiResponse<T>>(responseStream, jsonSerializerOptions).ConfigureAwait(false)
                : await JsonSerializer.DeserializeAsync<ApiResponse<T>>(responseStream, jsonSerializerOptions, (CancellationToken)cancellationToken).ConfigureAwait(false);

            if (apiResponse != null)
            {
                return apiResponse.Data;
            }

            throw new ApiException("Error reading the stream", new JsonException());

        }
        catch (Exception ex) { throw HandleException(ex, cancellationToken); }
    }

    private string BuildUrl(string url)
    {
        return string.IsNullOrWhiteSpace(_baseUrl) ? url
            : $"{_baseUrl}{url}";
    }

    private Exception HandleException(
        Exception ex,
        CancellationToken? cancellationToken
    )
    {
        return ex switch
        {
            HttpRequestException httpEx when httpEx.StatusCode.HasValue =>
                new ApiException(
                    $"HTTP request error: {httpEx.Message}",
                    httpEx,
                    httpEx.StatusCode
                ),

            HttpRequestException httpEx =>
                new ApiException(
                    $"HTTP request error: {httpEx.Message}",
                    httpEx
                ),

            TaskCanceledException taskCanceledEx
            when taskCanceledEx.CancellationToken == cancellationToken =>
                new ApiException(
                    "Request was canceled.",
                    taskCanceledEx
                ),

            JsonException jsonEx =>
                new ApiException("Error deserializing the response.", jsonEx),

            _ => new ApiException($"An error occurred: {ex.Message}", ex)
        };

    }
}
