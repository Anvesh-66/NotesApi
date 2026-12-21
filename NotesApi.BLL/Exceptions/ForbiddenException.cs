namespace NotesApi.BLL.Exceptions;

//handler turns this into 403 (logged in, but not allowed to touch THIS note)
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}
