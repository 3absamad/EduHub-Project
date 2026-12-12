
using EduHub.Application.Common;
using EduHub.Application.Dtos.CouponDtos;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Persistence.Repositories;
using EduHub.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UnitOfWork = EduHub.Infrastructure.Persistence.Repositories.UnitOfWork;

namespace EduHub.UnitTests;

/// <summary>
/// Unit tests for <see cref="CouponService"/> covering creation, validation, and soft deletion.
/// </summary>
public sealed class CouponServiceTests : IDisposable
{
    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    private readonly AppDbContext _db;
    private readonly CouponService _sut;

    /// <summary>
    /// Initializes an in-memory SQLite database and configures the coupon service under test.
    /// </summary>
    public CouponServiceTests()
    {
        _conn.Open();
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options);
        _db.Database.EnsureCreated();
        _sut = new CouponService(new UnitOfWork(_db));
    }

    /// <summary>
    /// Verifies that coupon codes are normalized to uppercase and duplicate codes return a conflict error.
    /// </summary>
    [Fact]
    public async Task CreateAsync_NormalizesCodeToUppercase_AndRejectsDuplicatesWithConflict()
    {
        var first = await _sut.CreateAsync(new("welcome10", DiscountType.Percentage, 10m, null, 100, null));
        first.IsSuccess.Should().BeTrue();
        first.Value!.Code.Should().Be("WELCOME10");

        var duplicate = await _sut.CreateAsync(new("WELCOME10", DiscountType.Percentage, 10m, null, 100, null));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Type.Should().Be(ErrorType.Conflict);
    }

    /// <summary>
    /// Verifies that valid coupons return the discounted price while expired coupons are reported as invalid.
    /// </summary>
    [Fact]
    public async Task ValidateAsync_ReturnsDiscountedPriceForValidCoupon_AndInvalidForExpired()
    {
        var user = new User { UserName = "inst@test.local", Email = "inst@test.local", FirstName = "A", LastName = "B" };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _db.Instructors.Add(new Instructor { InstructorId = user.Id });
        var cat = new Category { Name = "Dev" };
        _db.Categories.Add(cat);
        await _db.SaveChangesAsync();

        var sub = new SubCategory { Name = "Web", CategoryId = cat.Id };
        _db.SubCategories.Add(sub);
        await _db.SaveChangesAsync();

        var course = new Course
        {
            Title = "Course",
            Description = "Desc",
            Price = 200m,
            Level = CourseLevel.Beginner,
            Status = CourseStatus.Published,
            InstructorId = user.Id,
            SubCategoryId = sub.Id
        };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        await _sut.CreateAsync(new("SAVE50", DiscountType.FixedAmount, 50m, DateTime.UtcNow.AddDays(5), null, null));
        await _sut.CreateAsync(new("EXPIRED", DiscountType.FixedAmount, 50m, DateTime.UtcNow.AddDays(-1), null, null));

        var valid = await _sut.ValidateAsync(new("save50", course.Id));
        valid.IsSuccess.Should().BeTrue();
        valid.Value!.Valid.Should().BeTrue();
        valid.Value.DiscountAmount.Should().Be(50m);
        valid.Value.FinalPrice.Should().Be(150m);

        var expired = await _sut.ValidateAsync(new("expired", course.Id));
        expired.IsSuccess.Should().BeTrue();
        expired.Value!.Valid.Should().BeFalse();
        expired.Value.FinalPrice.Should().Be(200m);
    }

    /// <summary>
    /// Verifies that deleting a coupon soft-deletes it by setting <c>IsActive</c> to <see langword="false"/>.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_SoftDeletesCouponBySettingIsActiveFalse()
    {
        var created = await _sut.CreateAsync(new("SOFTDEL", DiscountType.Percentage, 15m, null, null, null));
        var deleted = await _sut.DeleteAsync(created.Value!.Id);

        deleted.IsSuccess.Should().BeTrue();
        var entity = await _db.Coupons.AsNoTracking().FirstAsync(c => c.Id == created.Value.Id);
        entity.IsActive.Should().BeFalse();
    }

    /// <summary>
    /// Disposes the test database context and underlying SQLite connection.
    /// </summary>
    public void Dispose()
    {
        _db.Dispose();
        _conn.Dispose();
    }
}
