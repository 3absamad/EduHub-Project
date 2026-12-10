namespace EduHub.Application.Dtos.PaymentDtos;

/// <summary>Request payload for starting a paid course checkout session.</summary>
public sealed record CheckoutRequest(
    string? CouponCode,
    string? SuccessUrl = null,
    string? CancelUrl = null);

/// <summary>Response returned after initiating checkout.</summary>
public sealed record CheckoutResponse(
    string? CheckoutUrl,
    bool EnrolledDirectly,
    int EnrollmentId,
    int? PaymentId,
    decimal FinalAmount,
    string Currency);

/// <summary>Request payload for confirming a Stripe Checkout Session after browser redirect.</summary>
public sealed record ConfirmCheckoutRequest(string SessionId);

/// <summary>Result of confirming a Stripe Checkout Session.</summary>
public sealed record PaymentConfirmationResponse(
    int PaymentId,
    int EnrollmentId,
    int CourseId,
    string CourseTitle,
    decimal Amount,
    string Currency,
    PaymentStatus PaymentStatus,
    string EnrollmentStatus,
    bool Activated);

/// <summary>Student payment history entry.</summary>
public sealed record PaymentResponse(
    int PaymentId,
    int EnrollmentId,
    int CourseId,
    string CourseTitle,
    decimal Amount,
    string Currency,
    DateTime PaymentDate,
    string PaymentMethod,
    PaymentStatus Status,
    string? CouponCode);
