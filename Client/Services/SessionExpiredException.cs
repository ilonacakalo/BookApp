namespace Client.Services;

public class SessionExpiredException : ApiException
{
    public SessionExpiredException() : base("The session has expired.")
    {
    }
}
