using EduHub.Domain.Constants;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EduHub.Infrastructure.Persistence;

public sealed class DbSeeder(IServiceScopeFactory scopes, IConfiguration config) : IHostedService
{
    public async Task StartAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<AppDbContext>();
        if (!db.Database.IsSqlServer())           
            await db.Database.EnsureCreatedAsync(ct);

        var roles = sp.GetRequiredService<RoleManager<Role>>();
        foreach (var role in Roles.All)
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new Role(role));

        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var users = sp.GetRequiredService<UserManager<User>>();
        if (await users.FindByEmailAsync(email) is not null) return;

        var admin = new User { UserName = email, Email = email, EmailConfirmed = true, FirstName = "Platform", LastName = "Admin" };
        var created = await users.CreateAsync(admin, password);
        if (!created.Succeeded)
            throw new InvalidOperationException("Admin seed failed: " + string.Join("; ", created.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(admin, Roles.Admin);
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;

    public static IServiceCollection Register(IServiceCollection s) => s.AddHostedService<DbSeeder>();
}