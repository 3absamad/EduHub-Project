using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;

namespace EduHub.UnitTests.TestHelpers;

/// <summary>
/// Ensures the three application roles exist in a test database before tests
/// that need role assignments run.
/// </summary>
public static class RoleSeeder
{
    /// <summary>
    /// Seeds the default <c>Student</c>, <c>Instructor</c>, and <c>Admin</c> roles when none exist.
    /// </summary>
    /// <param name="db">The test database context to populate.</param>
    public static void EnsureRoles(AppDbContext db)
    {
        if (db.Roles.Any())
            return;

        db.Roles.AddRange(
            new Role("Student") { NormalizedName = "STUDENT" },
            new Role("Instructor") { NormalizedName = "INSTRUCTOR" },
            new Role("Admin") { NormalizedName = "ADMIN" });
        db.SaveChanges();
    }
}