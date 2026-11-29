using EduHub.Application.Common.Errors;

public static partial class Errors
{
    public static readonly Error Forbidden = new("Forbidden", "You do not have permission for this action.", ErrorType.Forbidden);
    public static readonly Error Unauthorized = new("Unauthorized", "Authentication is required.", ErrorType.Unauthorized);
}