using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EduHub.Application.Auth
{
    /// <summary>Contains the data required to register a user account.</summary>
    public class RegisterRequest
    {
        /// <summary>Gets or sets the user's email address.</summary>
        [Required, EmailAddress] public string Email { get; set; } = "";
        /// <summary>Gets or sets the user's password.</summary>
        [Required, MinLength(8)] public string Password { get; set; } = "";
        /// <summary>Gets or sets the user's first name.</summary>
        [Required, MaxLength(100)] public string FirstName { get; set; } = "";
        /// <summary>Gets or sets the user's last name.</summary>
        [Required, MaxLength(100)] public string LastName { get; set; } = "";
        /// <summary>Gets or sets the requested user role.</summary>
        [Required] public string Role { get; set; } = "";
    }

}
