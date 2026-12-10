using EduHub.Domain.Constants;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;

namespace EduHub.UnitTests.Services;

/// <summary>
/// Unit tests for <see cref="SettingsService"/> validation and persistence.
/// </summary>
public class SettingsServiceTests
{
    /// <summary>
    /// Verifies that updating an unknown setting key returns not found.
    /// </summary>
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

    /// <summary>
    /// Verifies that non-numeric or non-positive setting values fail validation.
    /// </summary>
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

    /// <summary>
    /// Verifies that updating a known setting with a valid value persists the change.
    /// </summary>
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