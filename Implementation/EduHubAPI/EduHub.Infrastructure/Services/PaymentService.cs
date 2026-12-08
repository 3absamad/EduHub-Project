using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.PaymentDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="IPaymentService"/>.</summary>
public sealed class PaymentService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IStripeGateway stripeGateway,
    INotificationService notifications) : IPaymentService
{
    private const string DefaultCurrency = "EGP";

    /// <inheritdoc />
    public async Task<Result<CheckoutResponse>> CreateCheckoutAsync(
        int courseId,
        CheckoutRequest request,
        CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<CheckoutResponse>.Fail(Errors.Unauthorized);

        var studentId = currentUser.UserId.Value;

        var studentEmail = await unitOfWork.Repository<Student>()
            .Query()
            .Where(s => s.StudentId == studentId)
            .Select(s => s.User.Email)
            .FirstOrDefaultAsync(ct);

        if (studentEmail is null)
            return Result<CheckoutResponse>.Fail(Errors.Enrollment.StudentProfileMissing);

        var course = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == courseId)
            .Select(c => new { c.Id, c.Title, c.Price, c.Status, c.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (course is null)
            return Result<CheckoutResponse>.Fail(Errors.Enrollment.CourseNotFound);

        if (course.Status != CourseStatus.Published)
            return Result<CheckoutResponse>.Fail(Errors.Enrollment.CourseNotPublished);

        if (course.Price <= 0)
            return Result<CheckoutResponse>.Fail(Errors.Payment.FreeCourseUseEnroll);

        var enrollmentRepo = unitOfWork.Repository<Enrollment>();
        var existingEnrollment = await enrollmentRepo.Query()
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId, ct);

        if (existingEnrollment is not null && existingEnrollment.Status != EnrollmentStatuses.PendingPayment)
            return Result<CheckoutResponse>.Fail(Errors.Enrollment.AlreadyEnrolled);

        Coupon? coupon = null;
        var finalPrice = course.Price;

        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var code = request.CouponCode.Trim().ToUpperInvariant();
            coupon = await unitOfWork.Repository<Coupon>()
                .Query()
                .FirstOrDefaultAsync(c => c.Code == code, ct);

            var calc = PricingCalculator.Calculate(course.Price, coupon, courseId, DateTime.UtcNow);
            if (!calc.Valid)
                return Result<CheckoutResponse>.Fail(ErrorType.Validation, calc.Reason ?? Errors.Payment.InvalidCoupon.Message);

            finalPrice = calc.FinalPrice;
        }

        // If 100% discount coupon brings final price to 0, enroll directly without Stripe
        if (finalPrice == 0m)
        {
            var enrollment = existingEnrollment ?? new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId
            };
            enrollment.EnrollmentDate = DateTime.UtcNow;
            enrollment.ProgressPercentage = 0;
            enrollment.Status = EnrollmentStatuses.Active;

            if (existingEnrollment is null)
                await enrollmentRepo.AddAsync(enrollment, ct);
            else
                enrollmentRepo.Update(enrollment);

            if (coupon is not null)
            {
                coupon.UsedCount += 1;
                unitOfWork.Repository<Coupon>().Update(coupon);
            }

            await unitOfWork.SaveChangesAsync(ct);

            await NotifyEnrollmentAsync(studentId, course.InstructorId, course.Id, course.Title, ct);

            return Result<CheckoutResponse>.Success(new CheckoutResponse(
                null,
                EnrolledDirectly: true,
                enrollment.EnrollmentId,
                null,
                0m,
                DefaultCurrency));
        }

        // Paid checkout: create/reuse PendingPayment enrollment + Pending payment + Stripe Checkout Session
        var pendingEnrollment = existingEnrollment ?? new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.UtcNow,
            ProgressPercentage = 0,
            Status = EnrollmentStatuses.PendingPayment
        };

        if (existingEnrollment is null)
            await enrollmentRepo.AddAsync(pendingEnrollment, ct);

        await unitOfWork.SaveChangesAsync(ct);

        var paymentRepo = unitOfWork.Repository<Payment>();
        var payment = await paymentRepo.Query()
            .FirstOrDefaultAsync(p => p.EnrollmentId == pendingEnrollment.EnrollmentId, ct);

        if (payment is null)
        {
            payment = new Payment
            {
                EnrollmentId = pendingEnrollment.EnrollmentId,
                Amount = finalPrice,
                Currency = DefaultCurrency,
                PaymentDate = DateTime.UtcNow,
                PaymentMethod = "Stripe",
                TransactionStatus = PaymentStatus.Pending,
                CouponId = coupon?.Id
            };
            await paymentRepo.AddAsync(payment, ct);
        }
        else
        {
            payment.Amount = finalPrice;
            payment.Currency = DefaultCurrency;
            payment.PaymentDate = DateTime.UtcNow;
            payment.TransactionStatus = PaymentStatus.Pending;
            payment.CouponId = coupon?.Id;
            paymentRepo.Update(payment);
        }

        await unitOfWork.SaveChangesAsync(ct);

        var session = await stripeGateway.CreateCheckoutSessionAsync(
            new StripeCheckoutSessionRequest(
                course.Id,
                course.Title,
                finalPrice,
                DefaultCurrency,
                payment.PaymentId,
                pendingEnrollment.EnrollmentId,
                studentEmail),
            ct);

        payment.StripeSessionId = session.SessionId;
        paymentRepo.Update(payment);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<CheckoutResponse>.Success(new CheckoutResponse(
            session.Url,
            EnrolledDirectly: false,
            pendingEnrollment.EnrollmentId,
            payment.PaymentId,
            finalPrice,
            DefaultCurrency));
    }

    /// <inheritdoc />
    public async Task<Result> HandleWebhookAsync(string rawBody, string signatureHeader, CancellationToken ct = default)
    {
        var evt = stripeGateway.ParseWebhookEvent(rawBody, signatureHeader);
        if (evt is null)
            return Result.Fail(Errors.Payment.InvalidWebhookSignature);

        var eventRepo = unitOfWork.Repository<StripeEvent>();
        if (await eventRepo.Query().AnyAsync(e => e.EventId == evt.EventId, ct))
            return Result.Success();

        await eventRepo.AddAsync(new StripeEvent
        {
            EventId = evt.EventId,
            Type = evt.Type,
            ProcessedAt = DateTime.UtcNow
        }, ct);

        if (!string.IsNullOrWhiteSpace(evt.SessionId))
        {
            var paymentRepo = unitOfWork.Repository<Payment>();
            var payment = await paymentRepo.Query()
                .Include(p => p.Enrollment)
                .ThenInclude(e => e.Course)
                .Include(p => p.Coupon)
                .FirstOrDefaultAsync(p => p.StripeSessionId == evt.SessionId, ct);

            if (payment is not null)
            {
                if (evt.Type == "checkout.session.completed")
                {
                    payment.TransactionStatus = PaymentStatus.Paid;
                    payment.PaymentDate = DateTime.UtcNow;
                    paymentRepo.Update(payment);

                    payment.Enrollment.Status = EnrollmentStatuses.Active;
                    payment.Enrollment.EnrollmentDate = DateTime.UtcNow;
                    unitOfWork.Repository<Enrollment>().Update(payment.Enrollment);

                    if (payment.Coupon is not null)
                    {
                        payment.Coupon.UsedCount += 1;
                        unitOfWork.Repository<Coupon>().Update(payment.Coupon);
                    }

                    await unitOfWork.SaveChangesAsync(ct);

                    await NotifyEnrollmentAsync(
                        payment.Enrollment.StudentId,
                        payment.Enrollment.Course.InstructorId,
                        payment.Enrollment.CourseId,
                        payment.Enrollment.Course.Title,
                        ct);

                    return Result.Success();
                }

                if (evt.Type is "checkout.session.expired" or "checkout.session.async_payment_failed")
                {
                    payment.TransactionStatus = evt.Type == "checkout.session.expired"
                        ? PaymentStatus.Cancelled
                        : PaymentStatus.Failed;
                    paymentRepo.Update(payment);
                }
            }
        }

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<PaymentResponse>>> GetMineAsync(CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<IReadOnlyList<PaymentResponse>>.Fail(Errors.Unauthorized);

        var studentId = currentUser.UserId.Value;

        var items = await unitOfWork.Repository<Payment>()
            .Query()
            .Where(p => p.Enrollment.StudentId == studentId)
            .OrderByDescending(p => p.PaymentDate)
            .Select(p => new PaymentResponse(
                p.PaymentId,
                p.EnrollmentId,
                p.Enrollment.CourseId,
                p.Enrollment.Course.Title,
                p.Amount,
                p.Currency,
                p.PaymentDate,
                p.PaymentMethod,
                p.TransactionStatus,
                p.Coupon != null ? p.Coupon.Code : null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PaymentResponse>>.Success(items);
    }

    private async Task NotifyEnrollmentAsync(int studentId, int instructorId, int courseId, string courseTitle, CancellationToken ct)
    {
        await notifications.NotifyAsync(
            studentId,
            "Payment & enrollment confirmed",
            $"You are now enrolled in \"{courseTitle}\".",
            $"/courses/{courseId}",
            ct);

        await notifications.NotifyAsync(
            instructorId,
            "New student enrolled",
            $"A student enrolled in your course \"{courseTitle}\".",
            $"/courses/{courseId}",
            ct);
    }
}
