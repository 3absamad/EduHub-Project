namespace EduHub.Infrastructure.Services;

/// <summary>Configuration options for Stripe Checkout and Webhook verification.</summary>
public sealed class StripeOptions
{
    /// <summary>Gets the configuration section name.</summary>
    public const string SectionName = "Stripe";

    /// <summary>Gets or sets the Stripe secret key.</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Gets or sets the Stripe webhook signing secret.</summary>
    public string WebhookSecret { get; set; } = string.Empty;
    /// <summary>Gets or sets the checkout success URL.</summary>
    public string SuccessUrl { get; set; } = "https://localhost:7110/Payments/Success?session_id={CHECKOUT_SESSION_ID}";
    /// <summary>Gets or sets the checkout cancellation URL.</summary>
    public string CancelUrl { get; set; } = "https://localhost:7110/Payments/Cancel";
}
