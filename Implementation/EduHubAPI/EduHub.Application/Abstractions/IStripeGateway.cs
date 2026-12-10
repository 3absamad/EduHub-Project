namespace EduHub.Application.Abstractions;

/// <summary>Request parameters for creating a Stripe Checkout Session.</summary>
public sealed record StripeCheckoutSessionRequest(
    int CourseId,
    string CourseTitle,
    decimal Amount,
    string Currency,
    int PaymentId,
    int EnrollmentId,
    string CustomerEmail,
    string? SuccessUrl = null,
    string? CancelUrl = null);

/// <summary>Result returned by Stripe after creating a Checkout Session.</summary>
public sealed record StripeCheckoutSessionResult(string SessionId, string Url);

/// <summary>Status snapshot of a Stripe Checkout Session.</summary>
public sealed record StripeCheckoutSessionStatus(string SessionId, string Status, string PaymentStatus);

/// <summary>Parsed Stripe webhook event data.</summary>
public sealed record StripeWebhookEvent(string EventId, string Type, string? SessionId);

/// <summary>Abstraction over Stripe Checkout and Webhook signature verification for testability.</summary>
public interface IStripeGateway
{
    /// <summary>Creates a Stripe Checkout Session and returns its session ID and redirect URL.</summary>
    Task<StripeCheckoutSessionResult> CreateCheckoutSessionAsync(StripeCheckoutSessionRequest request, CancellationToken ct = default);

    /// <summary>Retrieves the current status of a Stripe Checkout Session.</summary>
    Task<StripeCheckoutSessionStatus?> GetCheckoutSessionAsync(string sessionId, CancellationToken ct = default);

    /// <summary>Verifies the Stripe-Signature header and parses the webhook payload; returns null if signature verification fails.</summary>
    StripeWebhookEvent? ParseWebhookEvent(string rawBody, string signatureHeader);
}
