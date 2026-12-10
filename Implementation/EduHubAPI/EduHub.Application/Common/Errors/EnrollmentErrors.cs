public static partial class Errors
{
    /// <summary>Error definitions for enrollment operations.</summary>
    public static class Enrollment
    {
        public static readonly Error CourseNotFound =
            new("Enrollment.CourseNotFound", "Course was not found.", ErrorType.NotFound);

        public static readonly Error CourseNotPublished =
            new("Enrollment.CourseNotPublished", "Only published courses can be enrolled in.", ErrorType.Unprocessable);

        public static readonly Error PaidCourseRequiresCheckout =
            new("Enrollment.PaidCourseRequiresCheckout", "This is a paid course. Please complete checkout to enroll.", ErrorType.Unprocessable);

        public static readonly Error AlreadyEnrolled =
            new("Enrollment.AlreadyEnrolled", "You are already enrolled in this course.", ErrorType.Conflict);

        public static readonly Error StudentProfileMissing =
            new("Enrollment.StudentProfileMissing", "A student profile is required to enroll in courses.", ErrorType.Forbidden);
    }

    /// <summary>Error definitions for coupon operations.</summary>
    public static class Coupon
    {
        public static readonly Error NotFound =
            new("Coupon.NotFound", "Coupon was not found.", ErrorType.NotFound);

        public static readonly Error DuplicateCode =
            new("Coupon.DuplicateCode", "A coupon with this code already exists.", ErrorType.Conflict);
    }

    /// <summary>Error definitions for payment operations.</summary>
    public static class Payment
    {
        public static readonly Error FreeCourseUseEnroll =
            new("Payment.FreeCourseUseEnroll", "This course is free. Use the free enrollment endpoint instead.", ErrorType.Validation);

        public static readonly Error InvalidWebhookSignature =
            new("Payment.InvalidWebhookSignature", "Invalid Stripe webhook signature.", ErrorType.Validation);

        public static readonly Error InvalidCoupon =
            new("Payment.InvalidCoupon", "The provided coupon code is invalid or expired.", ErrorType.Validation);

        public static readonly Error SessionNotFound =
            new("Payment.SessionNotFound", "Checkout session was not found.", ErrorType.NotFound);

        public static readonly Error GatewayNotConfigured =
            new("Payment.GatewayNotConfigured", "Stripe payment gateway is not configured on the server.", ErrorType.Unprocessable);
    }
}
