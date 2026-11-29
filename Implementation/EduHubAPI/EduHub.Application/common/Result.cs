namespace EduHub.Application.Common
{
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        Forbidden,
        Unauthorized,
        RateLimited,
        Failure
    }

    public sealed record Error(string Code, string Message, ErrorType Type)
    {
        public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
    }

    public class Result<T>
    {
        public T? Value { get; }
        public Error? Error { get; }
        public bool IsSuccess => Error is null;

        private Result(T? value, Error? error)
        {
            Value = value;
            Error = error;
        }

        public static Result<T> Success(T value) => new(value, null);
        public static Result<T> Fail(Error error) => new(default, error);
    }
}