using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.UnitTests.TestHelpers;

/// <summary>
/// Creates a fresh, isolated in-memory <see cref="AppDbContext"/> for each test,
/// avoiding the need for a real SQL Server instance.
/// </summary>
public static class TestDbContextFactory
{
    /// <summary>
    /// Creates a new <see cref="AppDbContext"/> backed by a uniquely named in-memory database.
    /// </summary>
    /// <returns>An isolated <see cref="AppDbContext"/> instance.</returns>
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}