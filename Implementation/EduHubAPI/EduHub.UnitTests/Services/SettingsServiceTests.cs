using EduHub.Domain.Constants;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;

namespace EduHub.UnitTests.Services;

public class SettingsServiceTests
{
    [Fact]
    public async Task UpdateAsync_UnknownKey_ReturnsNotFound()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var service = new SettingsService(db);

        // Act
        var result = await service.UpdateAsync("Not:AKnownKey", "5");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task UpdateAsync_ValueNotPositiveNumber_ReturnsValidationError()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var service = new SettingsService(db);

        // Act
        var result = await service.UpdateAsync(SettingKeys.MaxVideoSizeMb, "not-a-number");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public async Task UpdateAsync_ValidValue_CreatesOrUpdatesSetting()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var service = new SettingsService(db);

        // Act
        var result = await service.UpdateAsync(SettingKeys.MaxVideoSizeMb, "200");

        // Assert
        result.IsSuccess.Should().BeTrue();
        var settings = await service.GetAllAsync();
        settings.Should().ContainSingle(s => s.Key == SettingKeys.MaxVideoSizeMb && s.Value == "200");
    }
}