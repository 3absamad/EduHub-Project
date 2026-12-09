using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EduHub.Application.Auth
{
    /// <summary>Contains credentials used to authenticate a user.</summary>
    public class LoginRequest
    {
        /// <summary>Gets or sets the user's email address.</summary>
        [Required, EmailAddress] public string Email { get; set; } = "";
        /// <summary>Gets or sets the user's password.</summary>
        [Required] public string Password { get; set; } = "";
    }
}
