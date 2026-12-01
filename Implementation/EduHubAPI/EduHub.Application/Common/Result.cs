namespace EduHub.Application.Common;

public class Result
{
    public bool IsSuccess { get; protected init; }
    public string Error { get; protected init; } = string.Empty;
    public ErrorType? Type { get; protected init; }

    public static Result Success() => new() { IsSuccess = true };
    public static Result Fail(ErrorType type, string error) => new() { Type = type, Error = error };
    public static Result Fail(global::Error error) => new() { Type = error.Type, Error = error.Message };
}

public class Result<T> : Result
{
    public T? Value { get; private init; }
    public static Result<T> Success(T value) => new() { IsSuccess = true, Value = value };
    public new static Result<T> Fail(ErrorType type, string error) => new() { Type = type, Error = error };
    public new static Result<T> Fail(global::Error error) => new() { Type = error.Type, Error = error.Message };
}