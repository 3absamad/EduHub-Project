using EduHub.Infrastructure.Persistence;
using EduHubAPI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EduHub.IntegrationTests;

/// <summary>Web application factory configured with an isolated in-memory SQLite database for integration tests.</summary>
public class AppFactory : WebApplicationFactory<Program>
{
    /// <summary>Seeded administrator email used in integration tests.</summary>
    public const string AdminEmail = "admin@test.local";
    /// <summary>Seeded administrator password used in integration tests.</summary>
    public const string AdminPassword = "Admin@12345";

    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    /// <summary>Gets the auth endpoint rate limit used by this test host.</summary>
    protected virtual int AuthLimit => 1000;

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "integration-tests-signing-key-at-least-32-bytes",
            ["Seed:AdminEmail"] = AdminEmail,
            ["Seed:AdminPassword"] = AdminPassword,
            ["RateLimiting:AuthPermitLimit"] = AuthLimit.ToString()
        }));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            foreach (var d in services.Where(d => d.ServiceType.Name.StartsWith("IDbContextOptionsConfiguration")).ToList())
                services.Remove(d);

            _conn.Open();
            services.AddDbContext<AppDbContext>(o => o.UseSqlite(_conn));
        });
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _conn.Dispose();
    }
}

/// <summary>Test host factory configured with a strict auth rate limit for throttling tests.</summary>
public sealed class LowLimitAppFactory : AppFactory
{
    /// <inheritdoc />
    protected override int AuthLimit => 3;
}