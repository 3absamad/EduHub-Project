using EduHub.Application.Common.Result;

public class Result<T> : Result
{
    public T? Value { get; }
    private Result(T? value, Error? error) : base(error) => Value = value;
    public static Result<T> Success(T value) => new(value, null);
    public static new Result<T> Fail(Error error) => new(default, error);
}