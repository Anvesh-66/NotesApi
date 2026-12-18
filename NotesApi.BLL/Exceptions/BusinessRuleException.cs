namespace NotesApi.BLL.Exceptions;

//a business rule was broken (category missing, max notes, category still has notes), handler turns this into 400
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
