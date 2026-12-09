using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Auth
{
    /// <summary>Provides configuration values used to create and validate JWTs.</summary>
    public class JwtOptions
    {
        /// <summary>Gets or sets the token issuer.</summary>
        public string Issuer { get; set; } = string.Empty;
        /// <summary>Gets or sets the token audience.</summary>
        public string Audience { get; set; } = string.Empty;
        /// <summary>Gets or sets the signing key.</summary>
        public string Key { get; set; } = string.Empty;
        /// <summary>Gets or sets the access-token lifetime in minutes.</summary>
        public int ExpiryMinutes { get; set; } = 60;
        /// <summary>Gets or sets the refresh-token lifetime in days.</summary>
        public int RefreshTokenDays { get; set; } = 15;
    }
}
