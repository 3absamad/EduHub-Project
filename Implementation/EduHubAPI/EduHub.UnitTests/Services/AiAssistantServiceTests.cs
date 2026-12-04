using EduHub.Application.Abstractions;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;
using Moq;

namespace EduHub.UnitTests.Services;

public class AiAssistantServiceTests
{
    [Fact]
    public async Task AskAsync_CourseHasNoSuitableMaterials_ReturnsGroundedMessage_WithoutCallingAiClient()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Courses.Add(new Course { Id = 1, Title = "Course A", Description = "desc", InstructorId = 1, SubCategoryId = 1 });
        await db.SaveChangesAsync();

        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = new AiAssistantService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.AskAsync(courseId: 1, userId: 1, question: "What is covered in lesson 3?");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.IsAiGenerated.Should().BeTrue();
        result.Value.Answer.Should().Contain("do not provide enough information");
        aiClientMock.Verify(c => c.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AskAsync_CourseDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();

        var service = new AiAssistantService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.AskAsync(courseId: 999, userId: 1, question: "Anything?");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task AskAsync_LimiterRejects_ReturnsRateLimited_AndNeverCallsAiClient()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Courses.Add(new Course { Id = 1, Title = "Course A", Description = "desc", InstructorId = 1, SubCategoryId = 1 });
        await db.SaveChangesAsync();

        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var service = new AiAssistantService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.AskAsync(courseId: 1, userId: 1, question: "Anything?");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.RateLimited);
        aiClientMock.Verify(c => c.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}