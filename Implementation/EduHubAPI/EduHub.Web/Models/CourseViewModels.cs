using System.ComponentModel.DataAnnotations;
using EduHub.Web.Services;

namespace EduHub.Web.Models;

public sealed class CoursesCatalogViewModel
{
    public ApiResult<Paged<Course>> Courses { get; set; } = default!;
    public List<CategoryTreeItem> Categories { get; set; } = [];
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? Level { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; }
    public int Page { get; set; } = 1;
}

public sealed class CourseDetailsViewModel
{
    public ApiResult<CourseDetailsItem> Course { get; set; } = default!;
    public EnrollmentStatusItem? EnrollmentStatus { get; set; }
}

public sealed class CourseFormViewModel
{
    public int? Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100000)]
    public decimal Price { get; set; }

    public int Level { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "Please select a subcategory.")]
    public int SubCategoryId { get; set; }

    [MaxLength(1000)]
    public string? ThumbnailUrl { get; set; }

    public List<CategoryTreeItem> Categories { get; set; } = [];
}

public sealed class MyEnrollmentsViewModel
{
    public ApiResult<List<EnrollmentItem>> Enrollments { get; set; } = default!;
    public ApiResult<List<PaymentHistoryItem>> Payments { get; set; } = default!;
}

public sealed class PaymentSuccessViewModel
{
    public string? SessionId { get; set; }
    public bool EnrolledDirectly { get; set; }
    public int? CourseId { get; set; }
    public ApiResult<PaymentConfirmationItem>? Confirmation { get; set; }
}

public sealed class AdminDashboardViewModel
{
    public int PendingCoursesCount { get; set; }
    public List<Course> PendingCourses { get; set; } = [];
    public int TotalUsersCount { get; set; }
    public int TotalCouponsCount { get; set; }
    public int SettingsCount { get; set; }
}
