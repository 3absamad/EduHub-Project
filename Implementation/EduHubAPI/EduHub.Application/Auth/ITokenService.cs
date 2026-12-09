using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Auth
{
    /// <summary>Creates access tokens for authenticated users.</summary>
    public interface ITokenService
    {
        /// <summary>Creates a token for a user and their roles.</summary>
        /// <param name="user">The authenticated user.</param><param name="roles">The user's roles.</param>
        /// <returns>A signed access token.</returns>
        string CreateToken(User user, IList<string> roles);
    }
}
