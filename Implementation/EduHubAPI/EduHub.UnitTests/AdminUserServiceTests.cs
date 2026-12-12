using EduHub.Application.Common;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.UnitTests.Services;

/// <summary>
/// Unit tests for <see cref="AdminUserService"/> user search and status management behavior.
/// </summary>
public class AdminUserServiceTests
{
    private static async Task<(User user, Role role)> CreateUserWithRoleAsync(
        EduHub.Infrastructure.Persistence.AppDbContext db, string email, string roleName, bool isActive = true)
    {
        RoleSeeder.EnsureRoles(db);

        var role = await db.Roles.FirstOrDefaultAsync(r => r.Name == roleName)
            ?? throw new InvalidOperationException($"Role '{roleName}' not seeded in test DB.");

        var user = new User
        {
            UserName = email,
            Email = email,
            FirstName = "First",
            LastName = "Last",
            IsActive = isActive
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        await db.SaveChangesAsync();

        return (user, role);
    }

    /// <summary>
    /// Verifies that user search correctly filters results by active status.
    /// </summary>
    [Fact]
    public async Task SearchAsync_FiltersByIsActive()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        await CreateUserWithRoleAsync(db, "active@test.com", "Student", isActive: true);
        await CreateUserWithRoleAsync(db, "inactive@test.com", "Student", isActive: false);

        var service = new AdminUserService(db);

        // Act
        var result = await service.SearchAsync(search: null, role: null, isActive: true);

        // Assert
        result.Items.Should().ContainSingle();
        result.Items[0].Email.Should().Be("active@test.com");
    }

    /// <summary>
    /// Verifies that user search correctly filters results by assigned role.
    /// </summary>
    [Fact]
    public async Task SearchAsync_FiltersByRole()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        await CreateUserWithRoleAsync(db, "student@test.com", "Student");
        await CreateUserWithRoleAsync(db, "instructor@test.com", "Instructor");

        var service = new AdminUserService(db);

        // Act
        var result = await service.SearchAsync(search: null, role: "Instructor", isActive: null);

        // Assert
        result.Items.Should().ContainSingle();
        result.Items[0].Email.Should().Be("instructor@test.com");
    }

    /// <summary>
    /// Verifies that an administrator cannot disable their own account.
    /// </summary>
    [Fact]
    public async Task SetStatusAsync_DisablingSelf_ReturnsConflict()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var (admin, _) = await CreateUserWithRoleAsync(db, "admin@test.com", "Admin");

        var service = new AdminUserService(db);

        // Act
        var result = await service.SetStatusAsync(admin.Id, isActive: false, currentUserId: admin.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.Conflict);
    }

    /// <summary>
    /// Verifies that disabling the last active administrator returns a conflict error.
    /// </summary>
    [Fact]
    public async Task SetStatusAsync_DisablingLastActiveAdmin_ReturnsConflict()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var (admin, _) = await CreateUserWithRoleAsync(db, "admin@test.com", "Admin");
        var (otherUser, _) = await CreateUserWithRoleAsync(db, "other@test.com", "Student");

        var service = new AdminUserService(db);

        // Act: a different user (acting admin would normally be someone else) tries to disable the only admin.
        var result = await service.SetStatusAsync(admin.Id, isActive: false, currentUserId: otherUser.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.Conflict);
    }

    /// <summary>
    /// Verifies that disabling a user revokes all of their active refresh tokens.
    /// </summary>
    [Fact]
    public async Task SetStatusAsync_DisablingUser_RevokesRefreshTokens()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var (admin, _) = await CreateUserWithRoleAsync(db, "admin@test.com", "Admin");
        var (student, _) = await CreateUserWithRoleAsync(db, "student@test.com", "Student");

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = student.Id,
            TokenHash = "hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });
        await db.SaveChangesAsync();

        var service = new AdminUserService(db);

        // Act
        var result = await service.SetStatusAsync(student.Id, isActive: false, currentUserId: admin.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var token = db.RefreshTokens.First(t => t.UserId == student.Id);
        token.RevokedAt.Should().NotBeNull();
    }

    /// <summary>
    /// Verifies that updating status for a missing user returns a not-found error.
    /// </summary>
    [Fact]
    public async Task SetStatusAsync_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var service = new AdminUserService(db);

        // Act
        var result = await service.SetStatusAsync(999, isActive: false, currentUserId: 1);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.NotFound);
    }
}