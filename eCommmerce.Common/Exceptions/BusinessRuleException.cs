namespace eCommmerce.Common.Exceptions;

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message, 422) { }
}
