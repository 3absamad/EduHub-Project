using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Constants
{
    /// <summary>
    /// Provides constants for different setting keys.
    /// </summary>
    public static class SettingKeys
    {
        /// <summary>Configuration key for the daily AI usage limit per user.</summary>
        public const string AiDailyLimitPerUser = "Ai:DailyLimitPerUser";
        /// <summary>Configuration key for the minimum progress required to review a course.</summary>
        public const string ReviewMinProgressPercent = "Review:MinProgressPercent";
        /// <summary>Configuration key for the maximum uploaded video size.</summary>
        public const string MaxVideoSizeMb = "Upload:MaxVideoSizeMb";
    }
}
