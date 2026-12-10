using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduHub.Application.Auth;
using EduHub.Application.Dtos.EnrollmentDtos;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Enums;
using EduHub.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.IntegrationTests;

/// <summary>Integration tests for student course enrollment and access rules.</summary>
public sealed class EnrollmentTests(AppFactory factory) : IClassFixture<AppFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<AuthResponse> RegisterUserAsync(string role)
    {
        var email = $"u{Guid.NewGuid():N}@test.local";
        var res = await _client.PostAsJsonAsync("/api/auth/register",
            new { email, password = "Passw0rd123", firstName = "Test", lastName = "User", role });
        res.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await res.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    private HttpRequestMessage Authed(HttpMethod method, string url, string token, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) req.Content = JsonContent.Create(body);
        return req;
    }

    private async Task<(int FreeCourseId, int PaidCourseId, int DraftCourseId)> SeedCoursesAsync(int instructorId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cat = new Category { Name = $"Cat-{Guid.NewGuid():N}" };
        db.Categories.Add(cat);
        await db.SaveChangesAsync();

        var sub = new SubCategory { Name = $"Sub-{Guid.NewGuid():N}", CategoryId = cat.Id };
        db.SubCategories.Add(sub);
        await db.SaveChangesAsync();

        var free = new Course { Title = "Free", Description = "D", Price = 0m, Level = CourseLevel.Beginner, Status = CourseStatus.Published, InstructorId = instructorId, SubCategoryId = sub.Id };
        var paid = new Course { Title = "Paid", Description = "D", Price = 100m, Level = CourseLevel.Beginner, Status = CourseStatus.Published, InstructorId = instructorId, SubCategoryId = sub.Id };
        var draft = new Course { Title = "Draft", Description = "D", Price = 0m, Level = CourseLevel.Beginner, Status = CourseStatus.Draft, InstructorId = instructorId, SubCategoryId = sub.Id };
        db.Courses.AddRange(free, paid, draft);
        await db.SaveChangesAsync();

        return (free.Id, paid.Id, draft.Id);
    }

    /// <summary>Verifies free enrollment succeeds once and rejects duplicates, paid courses, and draft courses.</summary>
    [Fact]
    public async Task FreeEnrollment_SucceedsOnce_RejectsDuplicate_AndRejectsPaidOrDraft()
    {
        var instructor = await RegisterUserAsync(Roles.Instructor);
        var student = await RegisterUserAsync(Roles.Student);
        var (freeId, paidId, draftId) = await SeedCoursesAsync(instructor.UserId);

        var ok = await _client.SendAsync(Authed(HttpMethod.Post, $"/api/enrollments/courses/{freeId}", student.Token));
        ok.StatusCode.Should().Be(HttpStatusCode.Created);

        var dup = await _client.SendAsync(Authed(HttpMethod.Post, $"/api/enrollments/courses/{freeId}", student.Token));
        dup.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var paidRes = await _client.SendAsync(Authed(HttpMethod.Post, $"/api/enrollments/courses/{paidId}", student.Token));
        paidRes.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

        var draftRes = await _client.SendAsync(Authed(HttpMethod.Post, $"/api/enrollments/courses/{draftId}", student.Token));
        draftRes.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

        var statusRes = await _client.SendAsync(Authed(HttpMethod.Get, $"/api/enrollments/courses/{freeId}/status", student.Token));
        statusRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var status = await statusRes.Content.ReadFromJsonAsync<EnrollmentStatusResponse>();
        status!.IsEnrolled.Should().BeTrue();
        status.Status.Should().Be(EnrollmentStatuses.Active);
    }

    /// <summary>Verifies that enrollments in PendingPayment status are denied access to course progress.</summary>
    [Fact]
    public async Task PendingPaymentEnrollment_IsDeniedAccessToCourseProgress()
    {
        var instructor = await RegisterUserAsync(Roles.Instructor);
        var student = await RegisterUserAsync(Roles.Student);
        var (_, paidId, _) = await SeedCoursesAsync(instructor.UserId);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Enrollments.Add(new Enrollment
            {
                StudentId = student.UserId,
                CourseId = paidId,
                EnrollmentDate = DateTime.UtcNow,
                ProgressPercentage = 0,
                Status = EnrollmentStatuses.PendingPayment
            });
            await db.SaveChangesAsync();
        }

        var progressRes = await _client.SendAsync(Authed(HttpMethod.Get, $"/api/progress/courses/{paidId}", student.Token));
        progressRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
