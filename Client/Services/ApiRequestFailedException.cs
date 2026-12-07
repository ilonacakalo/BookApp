namespace Client.Services;

public class ApiRequestFailedException : ApiException
{
    public ApiRequestFailedException(int statusCode) : base($"The request failed with status code {statusCode}.")
    {
    }
}
