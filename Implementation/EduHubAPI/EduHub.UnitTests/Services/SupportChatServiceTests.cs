using EduHub.Application.Abstractions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;
using Moq;

namespace EduHub.UnitTests.Services;

public class SupportChatServiceTests
{
    [Fact]
    public async Task AskAsync_NoApprovedSupportDocuments_ReturnsGroundedMessage_WithoutCallingAiClient()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();

        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = new SupportChatService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.AskAsync(userId: 1, question: "How do refunds work?");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain("do not provide enough information");
        aiClientMock.Verify(c => c.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AskAsync_UnapprovedDocumentsAreIgnored()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.SupportDocuments.Add(new SupportDocument { Title = "Draft FAQ", Content = "Not yet approved.", IsApproved = false });
        await db.SaveChangesAsync();

        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = new SupportChatService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.AskAsync(userId: 1, question: "How do refunds work?");

        // Assert: the unapproved document must not be used as context.
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain("do not provide enough information");
        aiClientMock.Verify(c => c.CompleteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AskAsync_LimiterRejects_ReturnsRateLimited()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var aiClientMock = new Mock<IAiClient>();
        var limiterMock = new Mock<IAiUsageLimiter>();
        limiterMock.Setup(l => l.TryConsumeAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var service = new SupportChatService(db, aiClientMock.Object, limiterMock.Object);

        // Act
        var result = await service.AskAsync(userId: 1, question: "Anything?");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.RateLimited);
    }
}