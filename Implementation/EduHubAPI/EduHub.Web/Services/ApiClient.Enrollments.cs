namespace EduHub.Web.Services;

public sealed record EnrollmentItem(
    int EnrollmentId,
    int CourseId,
    string CourseTitle,
    string? ThumbnailUrl,
    string InstructorName,
    decimal ProgressPercentage,
    string Status,
    DateTime EnrollmentDate);

public sealed record EnrollmentStatusItem(
    int CourseId,
    bool IsEnrolled,
    string? Status,
    decimal ProgressPercentage);

public sealed record CheckoutItem(
    string? CheckoutUrl,
    bool EnrolledDirectly,
    int EnrollmentId,
    int? PaymentId,
    decimal FinalAmount,
    string Currency);

public sealed record CouponValidationItem(
    bool Valid,
    string? Reason,
    int? CouponId,
    string? Code,
    decimal OriginalPrice,
    decimal DiscountAmount,
    decimal FinalPrice);

public sealed partial class ApiClient
{
    public Task<ApiResult<EnrollmentItem>> EnrollFreeAsync(int courseId) =>
        Send<EnrollmentItem>(HttpMethod.Post, $"api/enrollments/courses/{courseId}", withToken: true);

    public Task<ApiResult<CheckoutItem>> CheckoutAsync(int courseId, string? couponCode = null) =>
        Send<CheckoutItem>(HttpMethod.Post, $"api/payments/checkout/courses/{courseId}", new { couponCode }, withToken: true);

    public Task<ApiResult<List<EnrollmentItem>>> MyEnrollmentsAsync() =>
        Send<List<EnrollmentItem>>(HttpMethod.Get, "api/enrollments/mine", withToken: true);

    public Task<ApiResult<EnrollmentStatusItem>> EnrollmentStatusAsync(int courseId) =>
        Send<EnrollmentStatusItem>(HttpMethod.Get, $"api/enrollments/courses/{courseId}/status", withToken: true);

    public Task<ApiResult<CouponValidationItem>> ValidateCouponAsync(string code, int courseId) =>
        Send<CouponValidationItem>(HttpMethod.Post, "api/coupons/validate", new { code, courseId }, withToken: true);
}
