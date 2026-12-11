
using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.AiDtos;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Persistence.Repositories;
using EduHub.Infrastructure.Services.Ai;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using UnitOfWork = EduHub.Infrastructure.Persistence.Repositories.UnitOfWork;

namespace EduHub.UnitTests;

/// <summary>
/// Unit tests for <see cref="AiService"/> covering lesson summaries, course Q&amp;A, rate limits, and support queries.
/// </summary>
public sealed class AiServiceTests : IDisposable
{
    private const string Transcript =
        "EF Core maps C# classes to database tables. It tracks changes to your objects and saves them with SaveChanges. " +
        "Controllers group related endpoints together in a Web API.";

    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    private readonly AppDbContext _db;
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IAiClient> _ai = new();
    private readonly AiService _sut;
    private int? _currentUser;

    /// <summary>
    /// Initializes an in-memory SQLite database and fake model client for AI service tests.
    /// </summary>
    public AiServiceTests()
    {
        _conn.Open();
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options);
        _db.Database.EnsureCreated();

        _user.Setup(u => u.UserId).Returns(() => _currentUser);
        _user.Setup(u => u.IsAdmin).Returns(false);
        SetupLlm(null);   // default: model unavailable -> built-in fallback

        _sut = new AiService(new UnitOfWork(_db), _user.Object, _ai.Object);
    }

    /// <summary>
    /// Disposes the test database context and SQLite connection.
    /// </summary>
    public void Dispose() { _db.Dispose(); _conn.Dispose(); }

    private void SetupLlm(string? reply) =>
        _ai.Setup(a => a.GenerateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
           .ReturnsAsync(reply);

    private async Task<int> AddUser(string email)
    {
        var u = new User { UserName = email, NormalizedUserName = email.ToUpper(), Email = email, NormalizedEmail = email.ToUpper(), FirstName = "A", LastName = "B" };
        _db.Users.Add(u);
        await _db.SaveChangesAsync();
        return u.Id;
    }

    /// <summary>Creates a published course with one lesson. The current user becomes the student.</summary>
    private async Task<(int CourseId, int LessonId)> SeedAsync(string? transcript = Transcript, bool enrolled = true)
    {
        var instructor = await AddUser("teacher@test.com");
        var student = await AddUser("student@test.com");
        _db.Instructors.Add(new Instructor { InstructorId = instructor });
        _db.Students.Add(new Student { StudentId = student });

        var subCategory = new SubCategory { Name = "Web", Category = new Category { Name = "Programming", Description = "d" } };
        var course = new Course
        {
            Title = "API",
            Description = "d",
            Price = 0m,
            Level = CourseLevel.Beginner,
            Status = CourseStatus.Published,
            InstructorId = instructor,
            SubCategory = subCategory,
            Modules = { new Module { Title = "M", OrderIndex = 1, Lessons = { new Lesson { Title = "EF lesson", ContentType = "Video", DurationInMinutes = 5, OrderIndex = 1, TranscriptText = transcript } } } }
        };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        if (enrolled)
        {
            _db.Enrollments.Add(new Enrollment { StudentId = student, CourseId = course.Id, Status = EnrollmentStatuses.Active });
            await _db.SaveChangesAsync();
        }
        _currentUser = student;
        return (course.Id, course.Modules.First().Lessons.First().Id);
    }

    // ---------- summary ----------
    /// <summary>
    /// Verifies that requesting a lesson summary without enrollment returns a forbidden result.
    /// </summary>
    [Fact]
    public async Task Summary_is_forbidden_when_not_enrolled()
    {
        var (_, lessonId) = await SeedAsync(enrolled: false);

        var result = await _sut.SummarizeLessonAsync(lessonId);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.Forbidden);
    }

    /// <summary>
    /// Verifies that requesting a summary for a non-existent lesson returns not found.
    /// </summary>
    [Fact]
    public async Task Summary_for_a_missing_lesson_is_not_found()
    {
        await SeedAsync();
        (await _sut.SummarizeLessonAsync(9999)).Type.Should().Be(ErrorType.NotFound);
    }

    /// <summary>
    /// Verifies that lessons without extractable text content cannot be summarized.
    /// </summary>
    [Fact]
    public async Task Lesson_without_text_cannot_be_summarized()
    {
        var (_, lessonId) = await SeedAsync(transcript: null);
        (await _sut.SummarizeLessonAsync(lessonId)).Type.Should().Be(ErrorType.Unprocessable);
    }

    /// <summary>
    /// Verifies that lesson summarization uses the configured language model reply when available.
    /// </summary>
    [Fact]
    public async Task Summary_uses_the_model_reply()
    {
        var (_, lessonId) = await SeedAsync();
        SetupLlm("A short summary.\n\n- first point\n- second point");

        var result = await _sut.SummarizeLessonAsync(lessonId);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Summary.Should().Be("A short summary.");
        result.Value.KeyPoints.Should().Equal("first point", "second point");
        result.Value.IsAiGenerated.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that lesson summarization falls back to built-in summarization when the model is disabled.
    /// </summary>
    [Fact]
    public async Task Summary_falls_back_to_the_built_in_one_when_the_model_is_off()
    {
        var (_, lessonId) = await SeedAsync();

        var result = await _sut.SummarizeLessonAsync(lessonId);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Summary.Should().NotBeNullOrWhiteSpace();
        result.Value.KeyPoints.Should().NotBeEmpty();
    }

    /// <summary>
    /// Verifies that repeated summary requests reuse the cached summary and only count usage once.
    /// </summary>
    [Fact]
    public async Task Summary_is_saved_once_and_counted_once()
    {
        var (_, lessonId) = await SeedAsync();

        await _sut.SummarizeLessonAsync(lessonId);
        var second = await _sut.SummarizeLessonAsync(lessonId);

        second.IsSuccess.Should().BeTrue();
        (await _db.LessonSummaries.CountAsync()).Should().Be(1);
        (await _db.AiUsageLogs.CountAsync()).Should().Be(1);
    }

    // ---------- ask ----------
    /// <summary>
    /// Verifies that course Q&amp;A answers from course materials and returns source citations.
    /// </summary>
    [Fact]
    public async Task Ask_answers_from_the_course_with_sources()
    {
        var (courseId, _) = await SeedAsync();
        SetupLlm("EF Core maps classes to tables.");

        var result = await _sut.AskCourseAsync(courseId, new AskRequest("How does EF Core map classes to tables?"));

        result.Value!.Grounded.Should().BeTrue();
        result.Value.Answer.Should().Be("EF Core maps classes to tables.");
        result.Value.Sources.Should().ContainSingle().Which.Title.Should().Be("EF lesson");
    }

    /// <summary>
    /// Verifies that off-topic questions do not invoke the external language model.
    /// </summary>
    [Fact]
    public async Task Ask_about_something_else_does_not_call_the_model()
    {
        var (courseId, _) = await SeedAsync();

        var result = await _sut.AskCourseAsync(courseId, new AskRequest("What is the capital of France?"));

        result.Value!.Grounded.Should().BeFalse();
        _ai.Verify(a => a.GenerateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Verifies that course Q&amp;A marks the response as ungrounded when the model replies <c>NOT_FOUND</c>.
    /// </summary>
    [Fact]
    public async Task Ask_is_not_grounded_when_the_model_says_NOT_FOUND()
    {
        var (courseId, _) = await SeedAsync();
        SetupLlm("NOT_FOUND");

        var result = await _sut.AskCourseAsync(courseId, new AskRequest("How does EF Core map classes to tables?"));

        result.Value!.Grounded.Should().BeFalse();
        result.Value.Sources.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that course Q&amp;A falls back to local course text search when the model is disabled.
    /// </summary>
    [Fact]
    public async Task Ask_falls_back_to_the_course_text_when_the_model_is_off()
    {
        var (courseId, _) = await SeedAsync();

        var result = await _sut.AskCourseAsync(courseId, new AskRequest("How does EF Core map classes to tables?"));

        result.Value!.Grounded.Should().BeTrue();
        result.Value.Answer.Should().Contain("EF Core maps");
    }

    /// <summary>
    /// Verifies that course Q&amp;A returns forbidden when the user is not enrolled in the course.
    /// </summary>
    [Fact]
    public async Task Ask_is_forbidden_when_not_enrolled()
    {
        var (courseId, _) = await SeedAsync(enrolled: false);
        (await _sut.AskCourseAsync(courseId, new AskRequest("EF Core?"))).Type.Should().Be(ErrorType.Forbidden);
    }

    /// <summary>
    /// Verifies that course Q&amp;A enforces the configured daily request limit per user.
    /// </summary>
    [Fact]
    public async Task Ask_stops_at_the_daily_limit()
    {
        var (courseId, _) = await SeedAsync();
        _db.PlatformSettings.Add(new PlatformSetting { Key = SettingKeys.AiDailyLimitPerUser, Value = "1", Description = "limit" });
        await _db.SaveChangesAsync();

        var first = await _sut.AskCourseAsync(courseId, new AskRequest("How does EF Core map classes to tables?"));
        var second = await _sut.AskCourseAsync(courseId, new AskRequest("How does EF Core map classes to tables?"));

        first.IsSuccess.Should().BeTrue();
        second.Type.Should().Be(ErrorType.RateLimited);

        var usage = await _sut.GetUsageAsync();
        usage.Value!.Should().Be(new AiUsageResponse(1, 1, 0));
    }

    // ---------- support ----------
    /// <summary>
    /// Verifies that support Q&amp;A uses only approved documents and supports anonymous callers.
    /// </summary>
    [Fact]
    public async Task Support_uses_only_approved_documents_and_works_anonymously()
    {
        _currentUser = null;
        _db.SupportDocuments.AddRange(
            new SupportDocument { Title = "Certificates", Content = "You receive a PDF certificate after you finish all the lessons.", IsApproved = true },
            new SupportDocument { Title = "Secret", Content = "The secret refund policy is internal only.", IsApproved = false });
        await _db.SaveChangesAsync();

        var ok = await _sut.SupportAskAsync(new AskRequest("How do I get a certificate?"));
        var hidden = await _sut.SupportAskAsync(new AskRequest("What is the secret refund policy?"));

        ok.Value!.Grounded.Should().BeTrue();
        ok.Value.Sources.Should().ContainSingle().Which.Title.Should().Be("Certificates");
        hidden.Value!.Grounded.Should().BeFalse();
    }

    /// <summary>
    /// Verifies that support Q&amp;A matches morphological topic queries such as enrollment and calls the model with approved docs.
    /// </summary>
    [Theory]
    [InlineData("enrollment")]
    [InlineData("How do I pay for a course?")]
    public async Task Support_topic_variants_match_approved_docs_and_call_model(string question)
    {
        _currentUser = null;
        _db.SupportDocuments.Add(new SupportDocument
        {
            Title = "Enrolling in a course",
            Content = "Paid courses use a secure checkout and you get access only after the payment is confirmed.",
            IsApproved = true
        });
        await _db.SaveChangesAsync();
        SetupLlm("Complete the secure checkout to unlock course access.");

        var result = await _sut.SupportAskAsync(new AskRequest(question));

        result.Value!.Grounded.Should().BeTrue();
        result.Value.Answer.Should().Be("Complete the secure checkout to unlock course access.");
    }
}
