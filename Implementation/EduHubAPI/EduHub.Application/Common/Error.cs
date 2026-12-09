
/// <summary>Represents a structured application error.</summary>
/// <param name="Code">The stable error code.</param>
/// <param name="Message">The user-facing error message.</param>
/// <param name="Type">The error category.</param>
public sealed record Error(string Code, string Message, ErrorType Type);

/// <summary>Provides commonly used application errors.</summary>
public static partial class Errors
{
    /// <summary>Indicates that the caller is not allowed to perform an action.</summary>
    public static readonly Error Forbidden = new("Forbidden", "You do not have permission for this action.", ErrorType.Forbidden);
    /// <summary>Indicates that authentication is required.</summary>
    public static readonly Error Unauthorized = new("Unauthorized", "Authentication is required.", ErrorType.Unauthorized);
}

/// <summary>Defines categories of application errors.</summary>
public enum ErrorType
{
    /// <summary>Indicates a validation error.</summary>
    Validation,
    /// <summary>Indicates that authentication is required.</summary>
    Unauthorized,
    /// <summary>Indicates that the caller is not allowed to perform an action.</summary>
    Forbidden,
    /// <summary>Indicates that the requested resource was not found.</summary>
    NotFound,
    /// <summary>Indicates a conflict with the current state of the resource.</summary>
    Conflict,
    /// <summary>Indicates that the request could not be processed.</summary>
    Unprocessable,
    /// <summary>Indicates that the rate limit has been exceeded.</summary>
    RateLimited,
    /// <summary>Indicates a general failure.</summary>
    Failure
}
