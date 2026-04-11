namespace RSMS.Application.Common.Exceptions;

public sealed class ForbiddenException : Exception
{
    public ForbiddenException() : base("Access to this resource is forbidden.") { }

    public ForbiddenException(string message) : base(message) { }
}
