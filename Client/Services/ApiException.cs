namespace Client.Services;

public abstract class ApiException : Exception
{
    protected ApiException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
