using EduHub.Application.Dtos.PaymentDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Endpoints for Stripe Checkout, webhook processing, and payment history.</summary>
/// <param name="paymentService">The payment service.</param>
[ApiController]
[Route("api/payments")]
[Authorize]
public sealed class PaymentsController(IPaymentService paymentService) : ControllerBase
{
    /// <summary>Creates a Stripe Checkout Session for a paid course (or enrolls directly if discounted price is 0).</summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="request">Optional coupon code.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Checkout session URL or direct enrollment details.</returns>
    /// <response code="200">Checkout initiated or enrolled directly.</response>
    /// <response code="400">Course is free or coupon is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">Course not found.</response>
    /// <response code="409">Already enrolled in this course.</response>
    /// <response code="422">Course is not published.</response>
    [HttpPost("checkout/courses/{courseId:int}")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(CheckoutResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Checkout(int courseId, [FromBody] CheckoutRequest? request, CancellationToken ct)
    {
        var result = await paymentService.CreateCheckoutAsync(courseId, request ?? new CheckoutRequest(null), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Verifies a Stripe Checkout Session after browser redirect and activates enrollment if paid.</summary>
    /// <param name="request">The Stripe Checkout Session identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Current payment and enrollment confirmation status.</returns>
    /// <response code="200">Session status retrieved and processed.</response>
    /// <response code="400">Session ID is missing or invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">Checkout session not found for this student.</response>
    [HttpPost("checkout/confirm")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(PaymentConfirmationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmCheckout([FromBody] ConfirmCheckoutRequest request, CancellationToken ct)
    {
        var result = await paymentService.ConfirmCheckoutAsync(request.SessionId, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Receives Stripe webhook events after verifying the Stripe-Signature header.</summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>200 OK if processed or already handled; 400 Bad Request if signature is invalid.</returns>
    /// <response code="200">Webhook processed or already handled idempotently.</response>
    /// <response code="400">Invalid Stripe webhook signature.</response>
    [HttpPost("webhook")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Webhook(CancellationToken ct)
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync(ct);
        var signature = Request.Headers["Stripe-Signature"].ToString();

        var result = await paymentService.HandleWebhookAsync(rawBody, signature, ct);
        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    /// <summary>Gets payment history for the authenticated student.</summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The student's payments ordered newest first.</returns>
    /// <response code="200">Returns payment history.</response>
    /// <response code="401">Authentication is required.</response>
    [HttpGet("mine")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(IReadOnlyList<PaymentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        var result = await paymentService.GetMineAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
