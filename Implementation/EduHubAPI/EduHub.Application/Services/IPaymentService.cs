using EduHub.Application.Dtos.PaymentDtos;

namespace EduHub.Application.Services;

/// <summary>Manages paid course checkout sessions, Stripe webhooks, and student payment history.</summary>
public interface IPaymentService
{
    /// <summary>Initiates checkout for a paid course (or enrolls directly if discounted price is 0).</summary>
    Task<Result<CheckoutResponse>> CreateCheckoutAsync(int courseId, CheckoutRequest request, CancellationToken ct = default);

    /// <summary>Verifies a Stripe Checkout Session after redirect and activates the enrollment if paid.</summary>
    Task<Result<PaymentConfirmationResponse>> ConfirmCheckoutAsync(string sessionId, CancellationToken ct = default);

    /// <summary>Processes a Stripe webhook payload idempotently after verifying its signature.</summary>
    Task<Result> HandleWebhookAsync(string rawBody, string signatureHeader, CancellationToken ct = default);

    /// <summary>Retrieves the current student's payment history.</summary>
    Task<Result<IReadOnlyList<PaymentResponse>>> GetMineAsync(CancellationToken ct = default);
}
