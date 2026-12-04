using EduHub.Application.Abstractions;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;
using Moq;

namespace EduHub.UnitTests.Services;

public class AiSummaryServiceTests
{
    [Fact]
    public async Task SummarizeAsync_LessonHasNoTranscript_ReturnsUnprocessable_AndNeverCallsAiClient()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Lessons.Add(new Lesson { Id = 1, ModuleId = 1, Title = "Lesson", ContentType = "video", DurationInMinutes = 5, OrderIndex = 1, TranscriptText = null });
        await db.SaveChangesAsync();

        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = new AiSummaryService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.SummarizeAsync(lessonId: 1, userId: 1);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.Unprocessable);
        aiClientMock.Verify(c => c.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SummarizeAsync_LessonNotFound_ReturnsNotFound()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();

        var service = new AiSummaryService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.SummarizeAsync(lessonId: 999, userId: 1);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task SummarizeAsync_Success_ResultIsAlwaysMarkedAsAiGenerated()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Lessons.Add(new Lesson { Id = 1, ModuleId = 1, Title = "Lesson", ContentType = "video", DurationInMinutes = 5, OrderIndex = 1, TranscriptText = "Some real transcript text." });
        await db.SaveChangesAsync();

        var aiClientMock = new Mock<IAiClient>();
        aiClientMock.Setup(c => c.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("- Point one\n- Point two");

        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = new AiSummaryService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.SummarizeAsync(lessonId: 1, userId: 1);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.IsAiGenerated.Should().BeTrue();
    }

    [Fact]
    public async Task SummarizeAsync_LimiterRejects_ReturnsRateLimited()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Lessons.Add(new Lesson { Id = 1, ModuleId = 1, Title = "Lesson", ContentType = "video", DurationInMinutes = 5, OrderIndex = 1, TranscriptText = "Some text." });
        await db.SaveChangesAsync();

        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var service = new AiSummaryService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.SummarizeAsync(lessonId: 1, userId: 1);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.RateLimited);
        aiClientMock.Verify(c => c.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}