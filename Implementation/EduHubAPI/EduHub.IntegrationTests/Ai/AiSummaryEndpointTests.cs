using System.Net;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using EduHub.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.IntegrationTests.Ai;

public class AiSummaryEndpointTests : IClassFixture<CustomWebAppFactory>
{
    private readonly CustomWebAppFactory _factory;

    public AiSummaryEndpointTests(CustomWebAppFactory factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// Seeds the full chain of parent rows (category → subcategory → instructor →
    /// course → module) that a lesson's foreign keys require, then adds the lesson itself.
    /// </summary>
    private static async Task SeedLessonAsync(AppDbContext db, int lessonId, string? transcriptText)
    {
        db.Categories.Add(new Category { Id = 1, Name = "Category " + lessonId });
        db.SubCategories.Add(new SubCategory { Id = lessonId, Name = "SubCategory " + lessonId, CategoryId = 1 });
        db.Users.Add(new User { Id = lessonId, UserName = $"instructor{lessonId}", Email = $"instructor{lessonId}@test.com", FirstName = "I", LastName = "One" });
        db.Instructors.Add(new Instructor { InstructorId = lessonId, Qualifications = "N/A", Rating = 0 });
        db.Courses.Add(new Course { Id = lessonId, Title = "Course", Description = "desc", InstructorId = lessonId, SubCategoryId = lessonId });
        db.Modules.Add(new Module { Id = lessonId, CourseId = lessonId, Title = "Module", OrderIndex = 1 });
        db.Lessons.Add(new Lesson { Id = lessonId, ModuleId = lessonId, Title = "Lesson", ContentType = "video", DurationInMinutes = 5, OrderIndex = 1, TranscriptText = transcriptText });
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Summarize_LessonHasNoTranscript_Returns422()
    {
        // Arrange
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await SeedLessonAsync(db, lessonId: 1, transcriptText: null);
        }

        var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsync("/api/ai/lessons/1/summary?userId=1", content: null);

        // Assert
        response.StatusCode.Should().Be((HttpStatusCode)422);
    }

    [Fact]
    public async Task Summarize_LessonNotFound_Returns404()
    {
        var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsync("/api/ai/lessons/999/summary?userId=1", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}