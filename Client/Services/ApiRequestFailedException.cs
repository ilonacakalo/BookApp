namespace Client.Services;

public class ApiRequestFailedException : ApiException
{
    public int StatusCode { get; }

    public ApiRequestFailedException(int statusCode) : base($"The request failed with status code {statusCode}.")
    {
        StatusCode = statusCode;
    }
}
