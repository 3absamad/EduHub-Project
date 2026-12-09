using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;


namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Associates a user with an application role.</summary>
    public class UserRole : IdentityUserRole<int>
    {
        //public int UserId { get; set; }
        //public int RoleId { get; set; }

        /// <summary>Gets or sets when the role was assigned.</summary>
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Gets or sets the associated user.</summary>
        public User User { get; set; } = null!;
        /// <summary>Gets or sets the associated role.</summary>
        public Role Role { get; set; } = null!;
    }
}
