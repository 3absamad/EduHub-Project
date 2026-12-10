/// <summary>Error definitions for admin user and settings management.</summary>
public static partial class Errors
{
    /// <summary>Administrator user and platform settings errors.</summary>
    public static class Admin
    {
        /// <summary>Indicates that the target user does not exist.</summary>
        public static readonly Error UserNotFound =
            new("Admin.UserNotFound", "User was not found.", ErrorType.NotFound);

        /// <summary>Indicates that an administrator cannot disable their own account.</summary>
        public static readonly Error CannotDisableSelf =
            new("Admin.CannotDisableSelf", "You cannot disable your own account.", ErrorType.Conflict);

        /// <summary>Indicates that the last remaining active administrator cannot be disabled.</summary>
        public static readonly Error CannotDisableLastAdmin =
            new("Admin.CannotDisableLastAdmin", "Cannot disable the last active admin.", ErrorType.Conflict);

        /// <summary>Indicates that the requested platform setting key does not exist.</summary>
        public static readonly Error SettingNotFound =
            new("Admin.SettingNotFound", "Setting key was not found.", ErrorType.NotFound);

        /// <summary>Indicates that a setting value is not a valid positive number.</summary>
        public static readonly Error InvalidSettingValue =
            new("Admin.InvalidSettingValue", "Setting value must be a number greater than 0.", ErrorType.Validation);
    }
}