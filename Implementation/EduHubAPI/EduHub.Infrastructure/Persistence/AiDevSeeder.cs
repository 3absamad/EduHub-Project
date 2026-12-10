using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EduHub.Infrastructure.Persistence;

/// <summary>Dev only (Seed:AiDemo=true): support docs + one published course with an enrolled student, to try the AI features.</summary>
public sealed class AiDevSeeder(IServiceScopeFactory scopes, IConfiguration config) : IHostedService
{
    /// <inheritdoc />
    public async Task StartAsync(CancellationToken ct)
    {
        if (!string.Equals(config["Seed:AiDemo"], "true", StringComparison.OrdinalIgnoreCase)) return;

        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        if (!await db.SupportDocuments.AnyAsync(ct))
        {
            db.SupportDocuments.AddRange(
                Doc("Registration", "To create an account open the Sign up page and enter your name, email and password. You can register as a Student to learn or as an Instructor to teach. If the email is already registered, log in instead."),
                Doc("Enrolling in a course", "Free courses open as soon as you click Enroll. Paid courses use a secure checkout and you get access only after the payment is confirmed."),
                Doc("Certificates", "You receive a PDF certificate after you finish all the lessons and reach the passing score on the quizzes. Anyone can verify a certificate with its verification code on the public verification page."),
                Doc("Technical problems", "If a video does not load, refresh the page and check your internet connection. Make sure you are enrolled and logged in. If the problem continues, contact platform support."));
            await db.SaveChangesAsync(ct);
        }

        if (await db.Courses.AnyAsync(ct)) return;

        var instructorId = await CreateUserAsync(users, db, "ai.instructor@eduhub.local", Roles.Instructor);
        var studentId = await CreateUserAsync(users, db, "ai.student@eduhub.local", Roles.Student);

        var subCategory = new SubCategory { Name = "Web Development", Category = new Category { Name = "Programming", Description = "Software development" } }; var course = new Course
        {
            Title = "ASP.NET Core Web API",
            Description = "Build a REST API step by step.",
            Price = 0m,
            Level = CourseLevel.Beginner,
            Status = CourseStatus.Published,
            PublishedAt = DateTime.UtcNow,
            InstructorId = instructorId,
            SubCategory = subCategory,
            Modules =
            {
                new Module
                {
                    Title = "Basics", OrderIndex = 1,
                    Lessons =
                    {
                        new Lesson { Title = "What is a Web API?", ContentType = "Video", DurationInMinutes = 8, OrderIndex = 1,
                            TranscriptText = "A Web API exposes data and actions over HTTP. Clients send requests and receive JSON responses. Controllers group related endpoints together. Status codes tell the client what happened." },
                        new Lesson { Title = "EF Core basics", ContentType = "Video", DurationInMinutes = 12, OrderIndex = 2,
                            TranscriptText = "EF Core maps C# classes to database tables. It tracks changes to your objects and writes only what changed when you call SaveChanges. Migrations keep the database schema in sync with your classes." }
                    }
                }
            }
        };
        db.Courses.Add(course);
        await db.SaveChangesAsync(ct);

        db.Enrollments.Add(new Enrollment { StudentId = studentId, CourseId = course.Id, Status = EnrollmentStatuses.Active, EnrollmentDate = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
    /// <summary>Registers <see cref="AiDevSeeder"/> as a hosted service.</summary>
    public static IServiceCollection Register(IServiceCollection s) => s.AddHostedService<AiDevSeeder>();

    private static SupportDocument Doc(string title, string content) =>
        new() { Title = title, Content = content, IsApproved = true, UpdatedAt = DateTime.UtcNow };

    private static async Task<int> CreateUserAsync(UserManager<User> users, AppDbContext db, string email, string role)
    {
        if (await users.FindByEmailAsync(email) is { } existing) return existing.Id;

        var user = new User { UserName = email, Email = email, EmailConfirmed = true, FirstName = "AI", LastName = role };
        var created = await users.CreateAsync(user, "Demo@12345");
        if (!created.Succeeded) throw new InvalidOperationException(string.Join("; ", created.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, role);
        if (role == Roles.Student) db.Students.Add(new Student { StudentId = user.Id });
        else db.Instructors.Add(new Instructor { InstructorId = user.Id });
        await db.SaveChangesAsync();
        return user.Id;
    }
}