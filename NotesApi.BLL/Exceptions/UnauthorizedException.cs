namespace NotesApi.BLL.Exceptions;

//handler turns this into 401 (wrong email or password)
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
