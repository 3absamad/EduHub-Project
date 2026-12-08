/// <summary>Error definitions for admin user and settings management.</summary>
public static partial class Errors
{
    public static class Admin
    {
        public static readonly Error UserNotFound =
            new("Admin.UserNotFound", "User was not found.", ErrorType.NotFound);

        public static readonly Error CannotDisableSelf =
            new("Admin.CannotDisableSelf", "You cannot disable your own account.", ErrorType.Conflict);

        public static readonly Error CannotDisableLastAdmin =
            new("Admin.CannotDisableLastAdmin", "Cannot disable the last active admin.", ErrorType.Conflict);

        public static readonly Error SettingNotFound =
            new("Admin.SettingNotFound", "Setting key was not found.", ErrorType.NotFound);

        public static readonly Error InvalidSettingValue =
            new("Admin.InvalidSettingValue", "Setting value must be a number greater than 0.", ErrorType.Validation);
    }
}