
public sealed record Error(string Code, string Message, ErrorType Type);

public static partial class Errors
{
    public static readonly Error Forbidden = new("Forbidden", "You do not have permission for this action.", ErrorType.Forbidden);
    public static readonly Error Unauthorized = new("Unauthorized", "Authentication is required.", ErrorType.Unauthorized);
}

public enum ErrorType { Validation, Unauthorized, Forbidden, NotFound, Conflict, Unprocessable, RateLimited, Failure }
