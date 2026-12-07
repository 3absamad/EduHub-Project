namespace EduHub.Infrastructure.Services;

/// <summary>Configuration options for Stripe Checkout and Webhook verification.</summary>
public sealed class StripeOptions
{
    public const string SectionName = "Stripe";

    public string SecretKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public string SuccessUrl { get; set; } = "https://localhost:7001/Payments/Success?session_id={CHECKOUT_SESSION_ID}";
    public string CancelUrl { get; set; } = "https://localhost:7001/Payments/Cancel";
}
