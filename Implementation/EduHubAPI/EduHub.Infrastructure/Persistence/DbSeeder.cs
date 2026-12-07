
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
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

        // Create database tables using EF Core migrations.
        await db.Database.MigrateAsync(ct);

        var roles = sp.GetRequiredService<RoleManager<Role>>();
        foreach (var role in Roles.All)
        {
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(new Role(role));

                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        $"Failed to create role {role}: " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
            return;

        var users = sp.GetRequiredService<UserManager<User>>();

        if (await users.FindByEmailAsync(email) is not null)
            return;

        var admin = new User
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "Platform",
            LastName = "Admin"
        };

        var created = await users.CreateAsync(admin, password);

        if (!created.Succeeded)
            throw new InvalidOperationException(
                "Admin seed failed: " +
                string.Join("; ", created.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(admin, Roles.Admin);

        await SeedDemoCouponsAsync(db, ct);
    }

    private static async Task SeedDemoCouponsAsync(AppDbContext db, CancellationToken ct)
    {
        if (!await db.Coupons.AnyAsync(c => c.Code == "WELCOME10", ct))
        {
            db.Coupons.Add(new Coupon
            {
                Code = "WELCOME10",
                DiscountType = DiscountType.Percentage,
                Value = 10m,
                IsActive = true
            });
        }

        if (!await db.Coupons.AnyAsync(c => c.Code == "FIXED50", ct))
        {
            db.Coupons.Add(new Coupon
            {
                Code = "FIXED50",
                DiscountType = DiscountType.FixedAmount,
                Value = 50m,
                IsActive = true
            });
        }

        await db.SaveChangesAsync(ct);
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;

    public static IServiceCollection Register(IServiceCollection s) =>
        s.AddHostedService<DbSeeder>();
}
