namespace NotesApi.BLL.Exceptions;

//for duplicate category name and for a note changed by someone else (rowversion), middleware turns this into 409
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
