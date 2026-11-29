using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace EduHub.Domain.Entities.UserManagment
{
    public class Role : IdentityRole<int>
    {
        public Role() { }
        public Role(string roleName) : base(roleName) { }

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
