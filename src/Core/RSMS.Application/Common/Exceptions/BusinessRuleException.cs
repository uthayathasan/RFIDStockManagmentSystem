namespace RSMS.Application.Common.Exceptions;

public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }

    public BusinessRuleException(string code, string message) : base(message)
    {
        Code = code;
    }

    public string? Code { get; }
}
