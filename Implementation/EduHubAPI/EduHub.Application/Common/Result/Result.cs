namespace EduHub.Application.Common.Result;

public class Result
{
    public Error? Error { get; }
    public bool IsSuccess => Error is null;
    protected Result(Error? error) => Error = error;
    public static Result Success() => new(null);
    public static Result Fail(Error error) => new(error);
}