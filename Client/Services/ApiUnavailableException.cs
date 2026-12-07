namespace Client.Services;

public class ApiUnavailableException : ApiException
{
    public ApiUnavailableException(Exception innerException) : base("The server could not be reached.", innerException)
    {
    }
}
