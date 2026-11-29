using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Auth
{
    public interface ITokenService
    {
        string CreateToken(User user, IList<string> roles);
    }
}
