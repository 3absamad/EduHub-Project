using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduHub.Application.Abstractions;
using EduHub.Application.Dtos.AiDtos;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using EduHub.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EduHub.IntegrationTests;

/// <summary>Deterministic stand-in for Gemini.</summary>
public sealed class FakeAiClient : IAiClient
{
    public Task<string?> GenerateAsync(string system, string prompt, CancellationToken ct) =>
        Task.FromResult<string?>(system.Contains("summarize", StringComparison.OrdinalIgnoreCase)
            ? "Fake summary.\n\n- first point\n- second point"
            : "Fake answer from the lesson.");
}

public sealed class AiAppFactory : AppFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(s =>
        {
            s.RemoveAll<IAiClient>();
            s.AddSingleton<IAiClient, FakeAiClient>();
        });
    }
}

public sealed class AiTests(AiAppFactory factory) : IClassFixture<AiAppFactory>
{
    private const string Transcript =
        "EF Core maps C# classes to database tables. It tracks changes to your objects and saves them with SaveChanges. " +
        "Controllers group related endpoints together in a Web API.";

    private readonly HttpClient _client = factory.CreateClient();
    private sealed record Reg(string Token, int UserId);

    // ---------- helpers ----------
    private Task<HttpResponseMessage> Send(HttpMethod method, string url, string? token = null, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        if (token is not null) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) req.Content = JsonContent.Create(body);
        return _client.SendAsync(req);
    }

    private async Task<Reg> Register(string role)
    {
        var res = await _client.PostAsJsonAsync("/api/auth/register",
            new { email = $"u{Guid.NewGuid():N}@test.local", password = "Passw0rd123", firstName = "T", lastName = "U", role });
        res.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await res.Content.ReadFromJsonAsync<Reg>())!;
    }

    private async Task<string> AdminToken()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new { email = AppFactory.AdminEmail, password = AppFactory.AdminPassword });
        return (await res.Content.ReadFromJsonAsync<Reg>())!.Token;
    }

    /// <summary>A published course with one lesson; the student is enrolled when enrolledStudentId is given.</summary>
    private async Task<(int CourseId, int LessonId)> SeedCourse(int instructorId, int? enrolledStudentId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var subCategory = new SubCategory { Name = "Web", Category = new Category { Name = $"Cat {Guid.NewGuid():N}", Description = "d" } };
        var course = new Course
        {
            Title = "API",
            Description = "d",
            Price = 0m,
            Level = CourseLevel.Beginner,
            Status = CourseStatus.Published,
            InstructorId = instructorId,
            SubCategory = subCategory,
            Modules = { new Module { Title = "M", OrderIndex = 1, Lessons = { new Lesson { Title = "EF lesson", ContentType = "Video", DurationInMinutes = 5, OrderIndex = 1, TranscriptText = Transcript } } } }
        };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        if (enrolledStudentId is { } sid)
        {
            db.Enrollments.Add(new Enrollment { StudentId = sid, CourseId = course.Id, Status = EnrollmentStatuses.Active });
            await db.SaveChangesAsync();
        }
        return (course.Id, course.Modules.First().Lessons.First().Id);
    }

    // ---------- summary ----------
    [Fact]
    public async Task Summary_without_login_is_401() =>
        (await Send(HttpMethod.Post, "/api/ai/lessons/1/summary")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

    [Fact]
    public async Task Summary_for_a_student_who_is_not_enrolled_is_403()
    {
        var teacher = await Register("Instructor");
        var student = await Register("Student");
        var (_, lessonId) = await SeedCourse(teacher.UserId, enrolledStudentId: null);

        (await Send(HttpMethod.Post, $"/api/ai/lessons/{lessonId}/summary", student.Token)).StatusCode
            .Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Enrolled_student_gets_a_summary_and_can_read_it_again()
    {
        var teacher = await Register("Instructor");
        var student = await Register("Student");
        var (_, lessonId) = await SeedCourse(teacher.UserId, student.UserId);

        var res = await Send(HttpMethod.Post, $"/api/ai/lessons/{lessonId}/summary", student.Token);

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = (await res.Content.ReadFromJsonAsync<LessonSummaryResponse>())!;
        body.Summary.Should().Be("Fake summary.");
        body.KeyPoints.Should().Equal("first point", "second point");
        body.IsAiGenerated.Should().BeTrue();

        (await Send(HttpMethod.Get, $"/api/ai/lessons/{lessonId}/summary", student.Token)).StatusCode
            .Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task The_course_owner_can_summarize_without_enrolling()
    {
        var teacher = await Register("Instructor");
        var (_, lessonId) = await SeedCourse(teacher.UserId, enrolledStudentId: null);

        (await Send(HttpMethod.Post, $"/api/ai/lessons/{lessonId}/summary", teacher.Token)).StatusCode
            .Should().Be(HttpStatusCode.OK);
    }

    // ---------- ask ----------
    [Fact]
    public async Task Ask_returns_a_grounded_answer_with_sources()
    {
        var teacher = await Register("Instructor");
        var student = await Register("Student");
        var (courseId, _) = await SeedCourse(teacher.UserId, student.UserId);

        var res = await Send(HttpMethod.Post, $"/api/ai/courses/{courseId}/ask", student.Token,
            new { question = "How does EF Core map classes to tables?" });

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = (await res.Content.ReadFromJsonAsync<AskResponse>())!;
        body.Grounded.Should().BeTrue();
        body.Answer.Should().Be("Fake answer from the lesson.");
        body.Sources.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Ask_about_something_outside_the_course_is_not_grounded()
    {
        var teacher = await Register("Instructor");
        var student = await Register("Student");
        var (courseId, _) = await SeedCourse(teacher.UserId, student.UserId);

        var res = await Send(HttpMethod.Post, $"/api/ai/courses/{courseId}/ask", student.Token,
            new { question = "What is the capital of France?" });

        (await res.Content.ReadFromJsonAsync<AskResponse>())!.Grounded.Should().BeFalse();
    }

    [Fact]
    public async Task Ask_with_an_empty_question_is_400()
    {
        var teacher = await Register("Instructor");
        var student = await Register("Student");
        var (courseId, _) = await SeedCourse(teacher.UserId, student.UserId);

        (await Send(HttpMethod.Post, $"/api/ai/courses/{courseId}/ask", student.Token, new { question = "" })).StatusCode
            .Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Usage_counts_the_requests_of_today()
    {
        var teacher = await Register("Instructor");
        var student = await Register("Student");
        var (courseId, lessonId) = await SeedCourse(teacher.UserId, student.UserId);

        await Send(HttpMethod.Post, $"/api/ai/lessons/{lessonId}/summary", student.Token);
        await Send(HttpMethod.Post, $"/api/ai/courses/{courseId}/ask", student.Token, new { question = "How does EF Core map classes to tables?" });

        var usage = (await (await Send(HttpMethod.Get, "/api/ai/usage", student.Token)).Content.ReadFromJsonAsync<AiUsageResponse>())!;
        usage.Used.Should().Be(2);
        usage.Remaining.Should().Be(usage.Limit - 2);
    }

    // ---------- support ----------
    [Fact]
    public async Task Support_chat_is_public_and_uses_only_approved_documents()
    {
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.SupportDocuments.AddRange(
                new SupportDocument { Title = "Certificates", Content = "You receive a PDF certificate after you finish all the lessons.", IsApproved = true },
                new SupportDocument { Title = "Hidden", Content = "The hidden zebra policy is internal only.", IsApproved = false });
            await db.SaveChangesAsync();
        }

        var ok = await Send(HttpMethod.Post, "/api/support/ask", body: new { question = "How do I get a certificate?" });
        var hidden = await Send(HttpMethod.Post, "/api/support/ask", body: new { question = "What is the hidden zebra policy?" });

        ok.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ok.Content.ReadFromJsonAsync<AskResponse>())!.Grounded.Should().BeTrue();
        (await hidden.Content.ReadFromJsonAsync<AskResponse>())!.Grounded.Should().BeFalse();
    }

    [Fact]
    public async Task Support_documents_are_admin_only()
    {
        var student = await Register("Student");

        (await Send(HttpMethod.Get, "/api/admin/support-documents", student.Token)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await Send(HttpMethod.Get, "/api/admin/support-documents")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Admin_can_create_update_and_delete_a_support_document()
    {
        var admin = await AdminToken();

        var created = await Send(HttpMethod.Post, "/api/admin/support-documents", admin,
            new { title = "Refunds", content = "Refund requests are handled by platform support.", isApproved = true });
        created.StatusCode.Should().Be(HttpStatusCode.OK);
        var id = (await created.Content.ReadFromJsonAsync<SupportDocumentResponse>())!.Id;

        var updated = await Send(HttpMethod.Put, $"/api/admin/support-documents/{id}", admin,
            new { title = "Refunds", content = "Updated text for refunds.", isApproved = false });
        (await updated.Content.ReadFromJsonAsync<SupportDocumentResponse>())!.IsApproved.Should().BeFalse();

        (await Send(HttpMethod.Delete, $"/api/admin/support-documents/{id}", admin)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Send(HttpMethod.Delete, $"/api/admin/support-documents/{id}", admin)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}