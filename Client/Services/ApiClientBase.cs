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

    protected async Task<T?> GetAsync<T>(string requestUri, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _http.GetAsync(requestUri, cancellationToken);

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
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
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
