using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Application.Dtos.PaymentDtos;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Enums;
using EduHub.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EduHub.IntegrationTests;

/// <summary>Deterministic fake Stripe gateway for payment integration tests.</summary>
public sealed class FakeStripeGateway : IStripeGateway
{
    /// <summary>Test signature accepted by <see cref="ParseWebhookEvent"/>.</summary>
    public const string ValidSig = "valid-test-sig";

    /// <summary>Gets the most recent checkout session creation request received.</summary>
    public StripeCheckoutSessionRequest? LastRequest { get; private set; }
    /// <summary>Gets the simulated Stripe session status dictionary keyed by session ID.</summary>
    public Dictionary<string, StripeCheckoutSessionStatus> SessionStatuses { get; } = new();

    /// <inheritdoc />
    public Task<StripeCheckoutSessionResult> CreateCheckoutSessionAsync(StripeCheckoutSessionRequest request, CancellationToken ct = default)
    {
        LastRequest = request;
        var sessionId = $"cs_test_{request.PaymentId}";
        SessionStatuses[sessionId] = new StripeCheckoutSessionStatus(sessionId, "open", "unpaid");
        return Task.FromResult(new StripeCheckoutSessionResult(sessionId, $"https://checkout.stripe.test/pay/{request.PaymentId}"));
    }

    /// <inheritdoc />
    public Task<StripeCheckoutSessionStatus?> GetCheckoutSessionAsync(string sessionId, CancellationToken ct = default) =>
        Task.FromResult(SessionStatuses.TryGetValue(sessionId, out var status) ? status : null);

    /// <inheritdoc />
    public StripeWebhookEvent? ParseWebhookEvent(string rawBody, string signatureHeader)
    {
        if (signatureHeader != ValidSig)
            return null;

        // Format for test payloads: "eventId|eventType|sessionId"
        var parts = rawBody.Split('|');
        return parts.Length >= 3 ? new StripeWebhookEvent(parts[0], parts[1], parts[2]) : null;
    }
}

/// <summary>Test host factory substituting <see cref="FakeStripeGateway"/> for real Stripe calls.</summary>
public sealed class PaymentAppFactory : AppFactory
{
    /// <summary>Gets the singleton fake Stripe gateway instance used in tests.</summary>
    public FakeStripeGateway Gateway { get; } = new();

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IStripeGateway>();
            services.AddSingleton<IStripeGateway>(Gateway);
        });
    }
}

/// <summary>Integration tests covering Stripe checkout, webhooks, and session confirmation.</summary>
public sealed class PaymentTests(PaymentAppFactory factory) : IClassFixture<PaymentAppFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<AuthResponse> RegisterUserAsync(string role)
    {
        var email = $"p{Guid.NewGuid():N}@test.local";
        var res = await _client.PostAsJsonAsync("/api/auth/register",
            new { email, password = "Passw0rd123", firstName = "Pay", lastName = "User", role });
        res.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await res.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    private async Task<(int CourseId, string CouponCode)> SeedPaidCourseWithCouponAsync(int instructorId, decimal discountPct)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cat = new Category { Name = $"Cat-{Guid.NewGuid():N}" };
        db.Categories.Add(cat);
        await db.SaveChangesAsync();

        var sub = new SubCategory { Name = $"Sub-{Guid.NewGuid():N}", CategoryId = cat.Id };
        db.SubCategories.Add(sub);
        await db.SaveChangesAsync();

        var course = new Course
        {
            Title = "Paid Course",
            Description = "Desc",
            Price = 200m,
            Level = CourseLevel.Intermediate,
            Status = CourseStatus.Published,
            InstructorId = instructorId,
            SubCategoryId = sub.Id
        };
        db.Courses.Add(course);

        var code = $"C{Guid.NewGuid():N}"[..10].ToUpperInvariant();
        db.Coupons.Add(new Coupon { Code = code, DiscountType = DiscountType.Percentage, Value = discountPct, IsActive = true });
        await db.SaveChangesAsync();

        return (course.Id, code);
    }

    /// <summary>Verifies checkout creation and idempotent webhook processing activate enrollment once.</summary>
    [Fact]
    public async Task Checkout_And_IdempotentWebhook_ActivatesEnrollmentOnce()
    {
        var instructor = await RegisterUserAsync(Roles.Instructor);
        var student = await RegisterUserAsync(Roles.Student);
        var (courseId, couponCode) = await SeedPaidCourseWithCouponAsync(instructor.UserId, 25m);

        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/payments/checkout/courses/{courseId}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", student.Token);
        req.Content = JsonContent.Create(new CheckoutRequest(couponCode));

        var checkoutRes = await _client.SendAsync(req);
        checkoutRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var checkout = (await checkoutRes.Content.ReadFromJsonAsync<CheckoutResponse>())!;
        checkout.EnrolledDirectly.Should().BeFalse();
        checkout.FinalAmount.Should().Be(150m);
        checkout.CheckoutUrl.Should().Contain("checkout.stripe.test");

        // Invalid signature returns 400
        var badWebhook = new HttpRequestMessage(HttpMethod.Post, "/api/payments/webhook");
        badWebhook.Headers.Add("Stripe-Signature", "wrong-sig");
        badWebhook.Content = new StringContent("evt_bad|checkout.session.completed|cs_x", Encoding.UTF8, "application/json");
        (await _client.SendAsync(badWebhook)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Valid webhook activates enrollment and increments coupon usage
        var sessionId = $"cs_test_{checkout.PaymentId}";
        var evtId = $"evt_{Guid.NewGuid():N}";
        var okWebhook = new HttpRequestMessage(HttpMethod.Post, "/api/payments/webhook");
        okWebhook.Headers.Add("Stripe-Signature", FakeStripeGateway.ValidSig);
        okWebhook.Content = new StringContent($"{evtId}|checkout.session.completed|{sessionId}", Encoding.UTF8, "application/json");
        (await _client.SendAsync(okWebhook)).StatusCode.Should().Be(HttpStatusCode.OK);

        // Duplicate webhook returns 200 without incrementing UsedCount twice
        var dupWebhook = new HttpRequestMessage(HttpMethod.Post, "/api/payments/webhook");
        dupWebhook.Headers.Add("Stripe-Signature", FakeStripeGateway.ValidSig);
        dupWebhook.Content = new StringContent($"{evtId}|checkout.session.completed|{sessionId}", Encoding.UTF8, "application/json");
        (await _client.SendAsync(dupWebhook)).StatusCode.Should().Be(HttpStatusCode.OK);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var enrollment = await db.Enrollments.FirstAsync(e => e.EnrollmentId == checkout.EnrollmentId);
        var coupon = await db.Coupons.FirstAsync(c => c.Code == couponCode);
        enrollment.Status.Should().Be(EnrollmentStatuses.Active);
        coupon.UsedCount.Should().Be(1);
    }

    /// <summary>Verifies failed payment webhooks leave enrollment in PendingPayment status.</summary>
    [Fact]
    public async Task FailedPaymentWebhook_KeepsEnrollmentPendingPayment()
    {
        var instructor = await RegisterUserAsync(Roles.Instructor);
        var student = await RegisterUserAsync(Roles.Student);
        var (courseId, _) = await SeedPaidCourseWithCouponAsync(instructor.UserId, 10m);

        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/payments/checkout/courses/{courseId}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", student.Token);
        req.Content = JsonContent.Create(new CheckoutRequest(null));

        var checkout = (await (await _client.SendAsync(req)).Content.ReadFromJsonAsync<CheckoutResponse>())!;
        var sessionId = $"cs_test_{checkout.PaymentId}";

        var failWebhook = new HttpRequestMessage(HttpMethod.Post, "/api/payments/webhook");
        failWebhook.Headers.Add("Stripe-Signature", FakeStripeGateway.ValidSig);
        failWebhook.Content = new StringContent($"evt_{Guid.NewGuid():N}|checkout.session.async_payment_failed|{sessionId}", Encoding.UTF8, "application/json");
        (await _client.SendAsync(failWebhook)).StatusCode.Should().Be(HttpStatusCode.OK);

        var progressReq = new HttpRequestMessage(HttpMethod.Get, $"/api/progress/courses/{courseId}");
        progressReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", student.Token);
        (await _client.SendAsync(progressReq)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    /// <summary>Verifies checkout confirmation activates paid enrollments and remains idempotent with subsequent webhooks.</summary>
    [Fact]
    public async Task ConfirmCheckout_WhenStripeSessionPaid_ActivatesEnrollment_AndWebhookRemainsIdempotent()
    {
        var instructor = await RegisterUserAsync(Roles.Instructor);
        var student = await RegisterUserAsync(Roles.Student);
        var (courseId, couponCode) = await SeedPaidCourseWithCouponAsync(instructor.UserId, 20m);

        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/payments/checkout/courses/{courseId}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", student.Token);
        req.Content = JsonContent.Create(new CheckoutRequest(
            couponCode,
            "https://localhost:7110/Payments/Success?session_id={CHECKOUT_SESSION_ID}",
            "https://localhost:7110/Payments/Cancel?courseId=" + courseId));

        var checkoutRes = await _client.SendAsync(req);
        checkoutRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var checkout = (await checkoutRes.Content.ReadFromJsonAsync<CheckoutResponse>())!;
        var sessionId = $"cs_test_{checkout.PaymentId}";

        factory.Gateway.LastRequest!.SuccessUrl.Should().Be("https://localhost:7110/Payments/Success?session_id={CHECKOUT_SESSION_ID}");
        factory.Gateway.LastRequest!.CancelUrl.Should().Be($"https://localhost:7110/Payments/Cancel?courseId={courseId}");

        // Simulate Stripe marking checkout session as paid
        factory.Gateway.SessionStatuses[sessionId] = new StripeCheckoutSessionStatus(sessionId, "complete", "paid");

        var confirmReq = new HttpRequestMessage(HttpMethod.Post, "/api/payments/checkout/confirm");
        confirmReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", student.Token);
        confirmReq.Content = JsonContent.Create(new ConfirmCheckoutRequest(sessionId));

        var confirmRes = await _client.SendAsync(confirmReq);
        confirmRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var confirmed = (await confirmRes.Content.ReadFromJsonAsync<PaymentConfirmationResponse>())!;
        confirmed.Activated.Should().BeTrue();
        confirmed.PaymentStatus.Should().Be(PaymentStatus.Paid);
        confirmed.EnrollmentStatus.Should().Be(EnrollmentStatuses.Active);
        confirmed.CourseId.Should().Be(courseId);

        // Subsequent webhook must not double-increment coupon usage
        var webhook = new HttpRequestMessage(HttpMethod.Post, "/api/payments/webhook");
        webhook.Headers.Add("Stripe-Signature", FakeStripeGateway.ValidSig);
        webhook.Content = new StringContent($"evt_{Guid.NewGuid():N}|checkout.session.completed|{sessionId}", Encoding.UTF8, "application/json");
        (await _client.SendAsync(webhook)).StatusCode.Should().Be(HttpStatusCode.OK);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var coupon = await db.Coupons.FirstAsync(c => c.Code == couponCode);
        coupon.UsedCount.Should().Be(1);
    }

    /// <summary>Verifies cross-student session confirmation returns 404 and untrusted return URLs fall back to configured defaults.</summary>
    [Fact]
    public async Task ConfirmCheckout_ForAnotherStudent_ReturnsNotFound_AndUntrustedReturnUrlFallsBack()
    {
        var instructor = await RegisterUserAsync(Roles.Instructor);
        var studentA = await RegisterUserAsync(Roles.Student);
        var studentB = await RegisterUserAsync(Roles.Student);
        var (courseId, _) = await SeedPaidCourseWithCouponAsync(instructor.UserId, 10m);

        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/payments/checkout/courses/{courseId}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentA.Token);
        req.Content = JsonContent.Create(new CheckoutRequest(null, "https://evil.example/steal", "https://evil.example/cancel"));

        var checkout = (await (await _client.SendAsync(req)).Content.ReadFromJsonAsync<CheckoutResponse>())!;
        var sessionId = $"cs_test_{checkout.PaymentId}";

        factory.Gateway.LastRequest!.SuccessUrl.Should().Be("https://localhost:7110/Payments/Success?session_id={CHECKOUT_SESSION_ID}");
        factory.Gateway.LastRequest!.CancelUrl.Should().Be("https://localhost:7110/Payments/Cancel");

        var confirmReq = new HttpRequestMessage(HttpMethod.Post, "/api/payments/checkout/confirm");
        confirmReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentB.Token);
        confirmReq.Content = JsonContent.Create(new ConfirmCheckoutRequest(sessionId));

        (await _client.SendAsync(confirmReq)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

/// <summary>Integration tests verifying behavior when Stripe credentials are not configured.</summary>
public sealed class UnconfiguredStripeTests(AppFactory factory) : IClassFixture<AppFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    /// <summary>Verifies checkout returns 422 Unprocessable Entity with a clear message when Stripe:SecretKey is missing.</summary>
    [Fact]
    public async Task Checkout_WhenStripeSecretKeyMissing_ReturnsUnprocessableWithClearMessage()
    {
        var instEmail = $"inst_{Guid.NewGuid():N}@test.local";
        var stuEmail = $"stu_{Guid.NewGuid():N}@test.local";

        var instRes = await _client.PostAsJsonAsync("/api/auth/register",
            new { email = instEmail, password = "Passw0rd123", firstName = "Inst", lastName = "User", role = Roles.Instructor });
        instRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var inst = (await instRes.Content.ReadFromJsonAsync<AuthResponse>())!;

        var stuRes = await _client.PostAsJsonAsync("/api/auth/register",
            new { email = stuEmail, password = "Passw0rd123", firstName = "Stu", lastName = "User", role = Roles.Student });
        stuRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var stu = (await stuRes.Content.ReadFromJsonAsync<AuthResponse>())!;

        int courseId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var cat = new Category { Name = $"Cat-{Guid.NewGuid():N}" };
            db.Categories.Add(cat);
            await db.SaveChangesAsync();

            var sub = new SubCategory { Name = $"Sub-{Guid.NewGuid():N}", CategoryId = cat.Id };
            db.SubCategories.Add(sub);
            await db.SaveChangesAsync();

            var course = new Course
            {
                Title = "Paid Course Unconfigured",
                Description = "Desc",
                Price = 100m,
                Level = CourseLevel.Beginner,
                Status = CourseStatus.Published,
                InstructorId = inst.UserId,
                SubCategoryId = sub.Id
            };
            db.Courses.Add(course);
            await db.SaveChangesAsync();
            courseId = course.Id;
        }

        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/payments/checkout/courses/{courseId}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", stu.Token);
        req.Content = JsonContent.Create(new CheckoutRequest(null));

        var res = await _client.SendAsync(req);
        res.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await res.Content.ReadAsStringAsync();
        body.Should().Contain("Stripe payment gateway is not configured");
    }
}
