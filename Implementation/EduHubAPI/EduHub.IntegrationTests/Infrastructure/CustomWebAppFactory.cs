using EduHub.Infrastructure.Persistence;
using EduHubAPI;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EduHub.IntegrationTests.Infrastructure;

/// <summary>
/// A test host that swaps the real SQL Server <see cref="AppDbContext"/> for an
/// isolated in-memory SQLite database, so integration tests run against a real
/// relational provider without needing SQL Server installed.
/// </summary>
public class CustomWebAppFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            _connection.Open();

            // Built directly (not via AddDbContext/UseSqlite), so the SQLite provider's
            // internal markers never get registered on the app's own service collection
            // alongside the SQL Server ones Program.cs already added — that combination
            // is what triggers EF Core's "two database providers registered" error.
            var sqliteOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            services.AddScoped(_ => new AppDbContext(sqliteOptions));

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _connection.Dispose();
    }
}