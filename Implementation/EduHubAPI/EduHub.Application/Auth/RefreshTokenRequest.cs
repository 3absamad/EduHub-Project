using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EduHub.Application.Auth
{

    public class RefreshTokenRequest
    {
        [Required] public string RefreshToken { get; set; } = "";
    }
}
