using EduHub.Application.Abstractions;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace EduHub.Infrastructure.Services;

/// <summary>Stripe.net implementation of <see cref="IStripeGateway"/>.</summary>
public sealed class StripeGateway(IOptions<StripeOptions> options) : IStripeGateway
{
    private readonly StripeOptions _options = options.Value;

    /// <inheritdoc />
    public async Task<StripeCheckoutSessionResult> CreateCheckoutSessionAsync(
        StripeCheckoutSessionRequest request,
        CancellationToken ct = default)
    {
        var client = new StripeClient(_options.SecretKey);
        var service = new SessionService(client);

        var sessionOptions = new SessionCreateOptions
        {
            Mode = "payment",
            CustomerEmail = string.IsNullOrWhiteSpace(request.CustomerEmail) ? null : request.CustomerEmail,
            SuccessUrl = _options.SuccessUrl,
            CancelUrl = _options.CancelUrl,
            LineItems =
            [
                new SessionLineItemOptions
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = request.Currency.ToLowerInvariant(),
                        UnitAmount = (long)Math.Round(request.Amount * 100m, MidpointRounding.AwayFromZero),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = request.CourseTitle
                        }
                    }
                }
            ],
            Metadata = new Dictionary<string, string>
            {
                ["paymentId"] = request.PaymentId.ToString(),
                ["enrollmentId"] = request.EnrollmentId.ToString(),
                ["courseId"] = request.CourseId.ToString()
            }
        };

        var session = await service.CreateAsync(sessionOptions, cancellationToken: ct);
        return new StripeCheckoutSessionResult(session.Id, session.Url);
    }

    /// <inheritdoc />
    public StripeWebhookEvent? ParseWebhookEvent(string rawBody, string signatureHeader)
    {
        if (string.IsNullOrWhiteSpace(_options.WebhookSecret) || string.IsNullOrWhiteSpace(signatureHeader))
            return null;

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(rawBody, signatureHeader, _options.WebhookSecret);
            var session = stripeEvent.Data.Object as Session;
            return new StripeWebhookEvent(stripeEvent.Id, stripeEvent.Type, session?.Id);
        }
        catch (StripeException)
        {
            return null;
        }
    }
}
