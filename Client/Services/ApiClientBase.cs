using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Client.Services;

public abstract class ApiClientBase
{
    private readonly HttpClient _http;

    protected ApiClientBase(HttpClient http)
    {
        _http = http;
    }

    protected Task<T?> GetAsync<T>(string requestUri, CancellationToken cancellationToken) =>
        SendAsync(
            token => _http.GetAsync(requestUri, token),
            (content, token) => content.ReadFromJsonAsync<T>(token),
            cancellationToken);

    protected Task PostAsync<TBody>(string requestUri, TBody body, CancellationToken cancellationToken) =>
        SendAsync(token => _http.PostAsJsonAsync(requestUri, body, token), cancellationToken);

    protected Task PutAsync<TBody>(string requestUri, TBody body, CancellationToken cancellationToken) =>
        SendAsync(token => _http.PutAsJsonAsync(requestUri, body, token), cancellationToken);

    protected Task DeleteAsync(string requestUri, CancellationToken cancellationToken) =>
        SendAsync(token => _http.DeleteAsync(requestUri, token), cancellationToken);

    private Task SendAsync(Func<CancellationToken, Task<HttpResponseMessage>> send, CancellationToken cancellationToken) =>
        SendAsync(send, (_, _) => Task.FromResult(true), cancellationToken);

    private static async Task<T> SendAsync<T>(
        Func<CancellationToken, Task<HttpResponseMessage>> send,
        Func<HttpContent, CancellationToken, Task<T>> read,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await send(cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new SessionExpiredException();
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ApiRequestFailedException((int)response.StatusCode);
            }

            try
            {
                return await read(response.Content, cancellationToken);
            }
            catch (JsonException)
            {
                throw new ApiRequestFailedException((int)response.StatusCode);
            }
        }
        catch (HttpRequestException) when (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiUnavailableException(exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApiUnavailableException(exception);
        }
    }
}
