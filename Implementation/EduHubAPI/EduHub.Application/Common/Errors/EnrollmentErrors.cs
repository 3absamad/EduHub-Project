public static partial class Errors
{
    /// <summary>Error definitions for enrollment operations.</summary>
    public static class Enrollment
    {
        /// <summary>Indicates that the requested course was not found.</summary>
        public static readonly Error CourseNotFound =
            new("Enrollment.CourseNotFound", "Course was not found.", ErrorType.NotFound);

        /// <summary>Indicates that enrollment is blocked because the course is not published.</summary>
        public static readonly Error CourseNotPublished =
            new("Enrollment.CourseNotPublished", "Only published courses can be enrolled in.", ErrorType.Unprocessable);

        /// <summary>Indicates that a paid course cannot use free enrollment and requires checkout.</summary>
        public static readonly Error PaidCourseRequiresCheckout =
            new("Enrollment.PaidCourseRequiresCheckout", "This is a paid course. Please complete checkout to enroll.", ErrorType.Unprocessable);

        /// <summary>Indicates that the student already has an enrollment in this course.</summary>
        public static readonly Error AlreadyEnrolled =
            new("Enrollment.AlreadyEnrolled", "You are already enrolled in this course.", ErrorType.Conflict);

        /// <summary>Indicates that the user lacks a student profile.</summary>
        public static readonly Error StudentProfileMissing =
            new("Enrollment.StudentProfileMissing", "A student profile is required to enroll in courses.", ErrorType.Forbidden);
    }

    /// <summary>Error definitions for coupon operations.</summary>
    public static class Coupon
    {
        /// <summary>Indicates that the requested coupon was not found.</summary>
        public static readonly Error NotFound =
            new("Coupon.NotFound", "Coupon was not found.", ErrorType.NotFound);

        /// <summary>Indicates that a coupon with the same code already exists.</summary>
        public static readonly Error DuplicateCode =
            new("Coupon.DuplicateCode", "A coupon with this code already exists.", ErrorType.Conflict);
    }

    /// <summary>Error definitions for payment operations.</summary>
    public static class Payment
    {
        /// <summary>Indicates that a free course should use the free enrollment endpoint instead of checkout.</summary>
        public static readonly Error FreeCourseUseEnroll =
            new("Payment.FreeCourseUseEnroll", "This course is free. Use the free enrollment endpoint instead.", ErrorType.Validation);

        /// <summary>Indicates that the Stripe webhook signature could not be verified.</summary>
        public static readonly Error InvalidWebhookSignature =
            new("Payment.InvalidWebhookSignature", "Invalid Stripe webhook signature.", ErrorType.Validation);

        /// <summary>Indicates that the supplied coupon code is invalid, inactive, or expired.</summary>
        public static readonly Error InvalidCoupon =
            new("Payment.InvalidCoupon", "The provided coupon code is invalid or expired.", ErrorType.Validation);

        /// <summary>Indicates that the Stripe checkout session was not found for the current student.</summary>
        public static readonly Error SessionNotFound =
            new("Payment.SessionNotFound", "Checkout session was not found.", ErrorType.NotFound);

        /// <summary>Indicates that Stripe secret credentials are not configured on the server.</summary>
        public static readonly Error GatewayNotConfigured =
            new("Payment.GatewayNotConfigured", "Stripe payment gateway is not configured on the server.", ErrorType.Unprocessable);
    }
}
