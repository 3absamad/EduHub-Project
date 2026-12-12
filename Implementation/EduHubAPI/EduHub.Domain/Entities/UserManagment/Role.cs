using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents an application role.</summary>
    public class Role : IdentityRole<int>
    {
        /// <summary>Initializes an empty role.</summary>
        public Role() { }
        /// <summary>Initializes a role with a name.</summary>
        /// <param name="roleName">The role name.</param>
        public Role(string roleName) : base(roleName) { }

        /// <summary>Gets the user-role assignments for this role.</summary>
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
