using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Constants
{
    /// <summary>
    /// Provides constants for different user roles.
    /// </summary>
    public static class Roles
    {
        /// <summary>Identifies a student account.</summary>
        public const string Student = "Student";
        /// <summary>Identifies an instructor account.</summary>
        public const string Instructor = "Instructor";
        /// <summary>Identifies an administrator account.</summary>
        public const string Admin = "Admin";
        /// <summary>Contains all supported user roles.</summary>
        public static readonly string[] All = [Student, Instructor, Admin];
    }
}
