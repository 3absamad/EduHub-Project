using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents a configurable platform setting.</summary>
    public class PlatformSetting
    {
        /// <summary>Gets or sets the setting key.</summary>
        public string Key { get; set; } = string.Empty;
        /// <summary>Gets or sets the setting value.</summary>
        public string Value { get; set; } = string.Empty;
        /// <summary>Gets or sets the optional setting description.</summary>
        public string? Description { get; set; }
    }
}
