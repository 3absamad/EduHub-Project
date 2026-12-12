namespace EduHub.Application.Common;

/// <summary>Represents the outcome of an application operation.</summary>
public class Result
{
    /// <summary>Gets whether the operation completed successfully.</summary>
    public bool IsSuccess { get; protected init; }
    /// <summary>Gets the failure message.</summary>
    public string Error { get; protected init; } = string.Empty;
    /// <summary>Gets the failure category.</summary>
    public ErrorType? Type { get; protected init; }

    /// <summary>Creates a successful result.</summary>
    /// <returns>A successful result.</returns>
    public static Result Success() => new() { IsSuccess = true };
    /// <summary>Creates a failed result.</summary>
    /// <param name="type">The failure category.</param><param name="error">The failure message.</param>
    public static Result Fail(ErrorType type, string error) => new() { Type = type, Error = error };
    /// <summary>Creates a failed result from an error object.</summary>
    /// <param name="error">The application error.</param>
    public static Result Fail(Error error) => Fail(error.Type, error.Message);
}

/// <summary>Represents the outcome of an application operation with a value.</summary>
/// <typeparam name="T">The result value type.</typeparam>
public class Result<T> : Result
{
    /// <summary>Gets the operation value.</summary>
    public T? Value { get; private init; }
    /// <summary>Creates a successful result containing a value.</summary>
    /// <param name="value">The result value.</param>
    public static Result<T> Success(T value) => new() { IsSuccess = true, Value = value };
    /// <summary>Creates a failed typed result.</summary>
    /// <param name="type">The failure category.</param><param name="error">The failure message.</param>
    public new static Result<T> Fail(ErrorType type, string error) => new() { Type = type, Error = error };
    /// <summary>Creates a failed typed result from an error object.</summary>
    /// <param name="error">The application error.</param>
    public new static Result<T> Fail(Error error) => Fail(error.Type, error.Message);
}
