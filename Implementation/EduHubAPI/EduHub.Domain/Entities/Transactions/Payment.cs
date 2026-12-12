using EduHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a payment made for an enrollment.</summary>
    public class Payment
    {
        /// <summary>Gets or sets the payment identifier.</summary>
        public int PaymentId { get; set; }
        /// <summary>Gets or sets the enrollment identifier.</summary>
        public int EnrollmentId { get; set; }
        /// <summary>Gets or sets the payment amount.</summary>
        public decimal Amount { get; set; }
        /// <summary>Gets or sets the payment currency.</summary>
        public string Currency { get; set; } = "EGP";                                 
        /// <summary>Gets or sets when the payment was created.</summary>
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        /// <summary>Gets or sets the payment method.</summary>
        public string PaymentMethod { get; set; } = string.Empty;
        /// <summary>Gets or sets the payment transaction status.</summary>
        public PaymentStatus TransactionStatus { get; set; } = PaymentStatus.Pending;
        /// <summary>Gets or sets the optional Stripe checkout session identifier.</summary>
        public string? StripeSessionId { get; set; }            
        /// <summary>Gets or sets the optional coupon identifier.</summary>
        public int? CouponId { get; set; }  

        /// <summary>Gets or sets the related enrollment.</summary>
        public Enrollment Enrollment { get; set; } = null!;
        /// <summary>Gets or sets the applied coupon.</summary>
        public Coupon? Coupon { get; set; }
    }
}
