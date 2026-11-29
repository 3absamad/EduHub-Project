using EduHub.Domain.Entities.Transactions;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>
    /// 
    /// </summary>
    public class User : IdentityUser<int>
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        //public string Email { get; set; } = string.Empty;  
        //public string PasswordHash { get; set; } = string.Empty;
        public string? Bio { get; set; }             
        public string? ProfilePictureUrl { get; set; }  
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public string FullName => $"{FirstName} {LastName}".Trim();

        public ICollection<UserRole> UserRoles { get; set; }= new List<UserRole>();
        public Student? StudentProfile { get; set; }
        public Instructor? InstructorProfile { get; set; }
        public ICollection<ForumPost> ForumPosts { get; set; } = new List<ForumPost>();
    }
}
