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
        public const string Student = "Student";
        public const string Instructor = "Instructor";
        public const string Admin = "Admin";
        public static readonly string[] All = [Student, Instructor, Admin];
    }
}
