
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

/// <summary>
/// Initializes the database, creates application roles,
/// optionally seeds the administrator account, and adds demo coupons.
/// </summary>
public sealed class DbSeeder(IServiceScopeFactory scopes, IConfiguration config) : IHostedService
{
    /// <summary>
    /// Runs database initialization and seed operations at application startup.
    /// </summary>
    public async Task StartAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<AppDbContext>();

        // Apply EF Core migrations to create and update database tables.

        if (db.Database.IsSqlServer())
        {
            await db.Database.MigrateAsync(ct);
        }
        else
        {
            await db.Database.EnsureCreatedAsync(ct);
        }


        var roles = sp.GetRequiredService<RoleManager<Role>>();

        foreach (var role in Roles.All)
        {
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(new Role(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role {role}: " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            await SeedDemoCouponsAsync(db, ct);
            return;
        }

        var users = sp.GetRequiredService<UserManager<User>>();

        var admin = await users.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "Platform",
                LastName = "Admin"
            };

            var created = await users.CreateAsync(admin, password);

            if (!created.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin seed failed: " +
                    string.Join("; ", created.Errors.Select(e => e.Description)));
            }
        }

        if (!await users.IsInRoleAsync(admin, Roles.Admin))
        {
            var roleResult = await users.AddToRoleAsync(admin, Roles.Admin);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Failed to assign Admin role: " +
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        await SeedDemoCouponsAsync(db, ct);
    }

    /// <summary>
    /// Adds demo coupons if they do not already exist.
    /// </summary>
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

    /// <summary>
    /// Stops the hosted service.
    /// </summary>
    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;

    /// <summary>
    /// Registers the database seeder as a hosted service.
    /// </summary>
    public static IServiceCollection Register(IServiceCollection s) =>
        s.AddHostedService<DbSeeder>();
}
