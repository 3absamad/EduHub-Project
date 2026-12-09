using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EduHub.Application.Auth
{

    /// <summary>Contains a refresh token used to obtain a new access token.</summary>
    public class RefreshTokenRequest
    {
        /// <summary>Gets or sets the refresh token.</summary>
        [Required] public string RefreshToken { get; set; } = "";
    }
}
