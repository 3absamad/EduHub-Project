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
        if (string.IsNullOrWhiteSpace(_options.SecretKey))
            throw new InvalidOperationException("Stripe secret key is not configured.");

        var client = new StripeClient(_options.SecretKey);
        var service = new SessionService(client);

        var sessionOptions = new SessionCreateOptions
        {
            Mode = "payment",
            CustomerEmail = string.IsNullOrWhiteSpace(request.CustomerEmail) ? null : request.CustomerEmail,
            SuccessUrl = string.IsNullOrWhiteSpace(request.SuccessUrl) ? _options.SuccessUrl : request.SuccessUrl,
            CancelUrl = string.IsNullOrWhiteSpace(request.CancelUrl) ? _options.CancelUrl : request.CancelUrl,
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
    public async Task<StripeCheckoutSessionStatus?> GetCheckoutSessionAsync(
        string sessionId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.SecretKey) || string.IsNullOrWhiteSpace(sessionId))
            return null;

        try
        {
            var client = new StripeClient(_options.SecretKey);
            var service = new SessionService(client);
            var session = await service.GetAsync(sessionId, cancellationToken: ct);
            return new StripeCheckoutSessionStatus(
                session.Id,
                session.Status ?? string.Empty,
                session.PaymentStatus ?? string.Empty);
        }
        catch (StripeException)
        {
            return null;
        }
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
