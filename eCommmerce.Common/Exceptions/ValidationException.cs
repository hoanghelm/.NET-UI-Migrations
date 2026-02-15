namespace eCommmerce.Common.Exceptions;

public class ValidationException : AppException
{
    public List<string> Errors { get; }

    public ValidationException(List<string> errors)
        : base("One or more validation errors occurred.", 400)
    {
        Errors = errors;
    }

    public ValidationException(string error) : this(new List<string> { error }) { }
}
