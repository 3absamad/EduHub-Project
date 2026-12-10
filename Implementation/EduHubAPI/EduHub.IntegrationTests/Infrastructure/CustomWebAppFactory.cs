
using EduHub.Infrastructure.Persistence;
using EduHubAPI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EduHub.IntegrationTests.Infrastructure;

/// <summary>
/// A test host that swaps the real SQL Server AppDbContext for an
/// isolated in-memory SQLite database and provides test-only JWT settings.
/// </summary>
public class CustomWebAppFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            var testSettings = new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "EduHub.IntegrationTests",
                ["Jwt:Audience"] = "EduHub.IntegrationTests",
                ["Jwt:Key"] = "EduHub-Test-Only-Signing-Key-2026-Not-For-Production",
                ["Jwt:ExpiryMinutes"] = "60",
                ["Jwt:RefreshTokenDays"] = "15"
            };

            configuration.AddInMemoryCollection(testSettings);
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            _connection.Open();

            var sqliteOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            services.AddScoped(_ => new AppDbContext(sqliteOptions));

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        });
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
