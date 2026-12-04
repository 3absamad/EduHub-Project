using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;

namespace EduHub.UnitTests.Services;

public class AiUsageLimiterTests
{
    [Fact]
    public async Task TryConsumeAsync_UnderLimit_ReturnsTrue()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var limiter = new AiUsageLimiter(db);

        // Act
        var result = await limiter.TryConsumeAsync(userId: 1, feature: "summary");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task TryConsumeAsync_AtDailyLimit_ReturnsFalse()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var limiter = new AiUsageLimiter(db);

        // Consume 20 times (the daily limit) first.
        for (var i = 0; i < 20; i++)
        {
            var consumed = await limiter.TryConsumeAsync(userId: 1, feature: "summary");
            consumed.Should().BeTrue($"request #{i + 1} should still be under the limit");
        }

        // Act: the 21st request should be rejected.
        var result = await limiter.TryConsumeAsync(userId: 1, feature: "summary");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task TryConsumeAsync_DifferentFeatures_HaveSeparateLimits()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var limiter = new AiUsageLimiter(db);

        for (var i = 0; i < 20; i++)
            await limiter.TryConsumeAsync(userId: 1, feature: "summary");

        // Act: "assistant" is a different feature, so it should have its own fresh limit.
        var result = await limiter.TryConsumeAsync(userId: 1, feature: "assistant");

        // Assert
        result.Should().BeTrue();
    }
}