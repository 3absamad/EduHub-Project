using EduHub.Domain.Entities.Transactions;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents an authenticated platform user.</summary>
    public class User : IdentityUser<int>
    {
        /// <summary>Gets or sets the application user identifier.</summary>
        public int UserId { get; set; }
        /// <summary>Gets or sets the user's first name.</summary>
        public string FirstName { get; set; } = string.Empty;
        /// <summary>Gets or sets the user's last name.</summary>
        public string LastName { get; set; } = string.Empty;
        //public string Email { get; set; } = string.Empty;  
        //public string PasswordHash { get; set; } = string.Empty;
        /// <summary>Gets or sets the optional user biography.</summary>
        public string? Bio { get; set; }             
        /// <summary>Gets or sets the optional profile-picture URL.</summary>
        public string? ProfilePictureUrl { get; set; }  
        /// <summary>Gets or sets when the account was created.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>Gets or sets when the account was last updated.</summary>
        public DateTime? UpdatedAt { get; set; }
        /// <summary>Gets or sets whether the account is active.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Gets the user's display name.</summary>
        public string FullName => $"{FirstName} {LastName}".Trim();

        /// <summary>Gets the user's role assignments.</summary>
        public ICollection<UserRole> UserRoles { get; set; }= new List<UserRole>();
        /// <summary>Gets or sets the student profile.</summary>
        public Student? StudentProfile { get; set; }
        /// <summary>Gets or sets the instructor profile.</summary>
        public Instructor? InstructorProfile { get; set; }
        /// <summary>Gets the forum posts authored by the user.</summary>
        public ICollection<ForumPost> ForumPosts { get; set; } = new List<ForumPost>();
    }
}
