using System.ComponentModel.DataAnnotations;
using EduHub.Web.Services;

namespace EduHub.Web.Models;

/// <summary>View model for the course catalog filter and listing page.</summary>
public sealed class CoursesCatalogViewModel
{
    /// <summary>Gets or sets the paged course search result.</summary>
    public ApiResult<Paged<Course>> Courses { get; set; } = default!;
    /// <summary>Gets or sets available categories for filtering.</summary>
    public List<CategoryTreeItem> Categories { get; set; } = [];
    /// <summary>Gets or sets the search query.</summary>
    public string? Search { get; set; }
    /// <summary>Gets or sets the selected category filter.</summary>
    public int? CategoryId { get; set; }
    /// <summary>Gets or sets the selected course difficulty level filter.</summary>
    public int? Level { get; set; }
    /// <summary>Gets or sets the minimum price filter.</summary>
    public decimal? MinPrice { get; set; }
    /// <summary>Gets or sets the maximum price filter.</summary>
    public decimal? MaxPrice { get; set; }
    /// <summary>Gets or sets the sort key.</summary>
    public string? SortBy { get; set; }
    /// <summary>Gets or sets the current 1-based page number.</summary>
    public int Page { get; set; } = 1;
}

/// <summary>View model for the course details and enrollment page.</summary>
public sealed class CourseDetailsViewModel
{
    /// <summary>Gets or sets the course details API result.</summary>
    public ApiResult<CourseDetailsItem> Course { get; set; } = default!;
    /// <summary>Gets or sets the student's enrollment status for the course, if authenticated as a student.</summary>
    public EnrollmentStatusItem? EnrollmentStatus { get; set; }
}

/// <summary>View model for creating or editing a course.</summary>
public sealed class CourseFormViewModel
{
    /// <summary>Gets or sets the course identifier when editing an existing course.</summary>
    public int? Id { get; set; }

    /// <summary>Gets or sets the course title.</summary>
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the course description.</summary>
    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the course price.</summary>
    [Range(0, 100000)]
    public decimal Price { get; set; }

    /// <summary>Gets or sets the course difficulty level.</summary>
    public int Level { get; set; }

    /// <summary>Gets or sets the target subcategory identifier.</summary>
    [Required, Range(1, int.MaxValue, ErrorMessage = "Please select a subcategory.")]
    public int SubCategoryId { get; set; }

    /// <summary>Gets or sets the optional thumbnail URL.</summary>
    [MaxLength(1000)]
    public string? ThumbnailUrl { get; set; }

    /// <summary>Gets or sets the category tree used to populate subcategory choices.</summary>
    public List<CategoryTreeItem> Categories { get; set; } = [];
}

/// <summary>View model for the student enrollments and payment history page.</summary>
public sealed class MyEnrollmentsViewModel
{
    /// <summary>Gets or sets the student's enrollments.</summary>
    public ApiResult<List<EnrollmentItem>> Enrollments { get; set; } = default!;
    /// <summary>Gets or sets the student's payment transactions.</summary>
    public ApiResult<List<PaymentHistoryItem>> Payments { get; set; } = default!;
}

/// <summary>View model for the Stripe checkout success confirmation page.</summary>
public sealed class PaymentSuccessViewModel
{
    /// <summary>Gets or sets the Stripe Checkout Session identifier.</summary>
    public string? SessionId { get; set; }
    /// <summary>Gets or sets a value indicating whether the student was enrolled directly via a 100% discount coupon.</summary>
    public bool EnrolledDirectly { get; set; }
    /// <summary>Gets or sets the course identifier.</summary>
    public int? CourseId { get; set; }
    /// <summary>Gets or sets the checkout confirmation result from the API.</summary>
    public ApiResult<PaymentConfirmationItem>? Confirmation { get; set; }
}

/// <summary>View model for the administrator overview dashboard.</summary>
public sealed class AdminDashboardViewModel
{
    /// <summary>Gets or sets the count of courses awaiting approval.</summary>
    public int PendingCoursesCount { get; set; }
    /// <summary>Gets or sets the preview list of pending courses.</summary>
    public List<Course> PendingCourses { get; set; } = [];
    /// <summary>Gets or sets the total registered user count.</summary>
    public int TotalUsersCount { get; set; }
    /// <summary>Gets or sets the total coupon count.</summary>
    public int TotalCouponsCount { get; set; }
    /// <summary>Gets or sets the total platform settings count.</summary>
    public int SettingsCount { get; set; }
}
