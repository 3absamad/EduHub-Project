using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Auth
{
    public class JwtOptions
    {
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public int ExpiryMinutes { get; set; } = 60;
        public int RefreshTokenDays { get; set; } = 15;
    }
}
