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

public sealed record PaymentConfirmationItem(
    int PaymentId,
    int EnrollmentId,
    int CourseId,
    string CourseTitle,
    decimal Amount,
    string Currency,
    int PaymentStatus,
    string EnrollmentStatus,
    bool Activated);

public sealed record CouponValidationItem(
    bool Valid,
    string? Reason,
    int? CouponId,
    string? Code,
    decimal OriginalPrice,
    decimal DiscountAmount,
    decimal FinalPrice);

public sealed record CouponItem(
    int Id,
    string Code,
    int DiscountType,
    decimal Value,
    DateTime? ExpiresAt,
    int? MaxUses,
    int UsedCount,
    bool IsActive,
    int? CourseId);

public sealed record PaymentHistoryItem(
    int PaymentId,
    int EnrollmentId,
    int CourseId,
    string CourseTitle,
    decimal Amount,
    string Currency,
    DateTime PaymentDate,
    string PaymentMethod,
    int Status,
    string? CouponCode);

public sealed partial class ApiClient
{
    public Task<ApiResult<EnrollmentItem>> EnrollFreeAsync(int courseId) =>
        Send<EnrollmentItem>(HttpMethod.Post, $"api/enrollments/courses/{courseId}", withToken: true);

    public Task<ApiResult<CheckoutItem>> CheckoutAsync(
        int courseId,
        string? couponCode = null,
        string? successUrl = null,
        string? cancelUrl = null) =>
        Send<CheckoutItem>(HttpMethod.Post, $"api/payments/checkout/courses/{courseId}", new { couponCode, successUrl, cancelUrl }, withToken: true);

    public Task<ApiResult<PaymentConfirmationItem>> ConfirmCheckoutAsync(string sessionId) =>
        Send<PaymentConfirmationItem>(HttpMethod.Post, "api/payments/checkout/confirm", new { sessionId }, withToken: true);

    public Task<ApiResult<List<EnrollmentItem>>> MyEnrollmentsAsync() =>
        Send<List<EnrollmentItem>>(HttpMethod.Get, "api/enrollments/mine", withToken: true);

    public Task<ApiResult<EnrollmentStatusItem>> EnrollmentStatusAsync(int courseId) =>
        Send<EnrollmentStatusItem>(HttpMethod.Get, $"api/enrollments/courses/{courseId}/status", withToken: true);

    public Task<ApiResult<List<PaymentHistoryItem>>> MyPaymentsAsync() =>
        Send<List<PaymentHistoryItem>>(HttpMethod.Get, "api/payments/mine", withToken: true);

    public Task<ApiResult<CouponValidationItem>> ValidateCouponAsync(string code, int courseId) =>
        Send<CouponValidationItem>(HttpMethod.Post, "api/coupons/validate", new { code, courseId }, withToken: true);

    public Task<ApiResult<Paged<CouponItem>>> CouponsAsync(int page = 1, int pageSize = 20) =>
        Send<Paged<CouponItem>>(HttpMethod.Get, $"api/coupons?page={page}&pageSize={pageSize}", withToken: true);

    public Task<ApiResult<CouponItem>> CreateCouponAsync(string code, int discountType, decimal value, DateTime? expiresAt, int? maxUses, int? courseId) =>
        Send<CouponItem>(HttpMethod.Post, "api/coupons", new { code, discountType, value, expiresAt, maxUses, courseId }, withToken: true);

    public Task<ApiResult<CouponItem>> UpdateCouponAsync(int id, int discountType, decimal value, DateTime? expiresAt, int? maxUses, bool isActive, int? courseId) =>
        Send<CouponItem>(HttpMethod.Put, $"api/coupons/{id}", new { discountType, value, expiresAt, maxUses, isActive, courseId }, withToken: true);

    public Task<ApiResult<object>> DeleteCouponAsync(int id) =>
        Send<object>(HttpMethod.Delete, $"api/coupons/{id}", withToken: true);
}
