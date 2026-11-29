using EduHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int EnrollmentId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EGP";                                 
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string PaymentMethod { get; set; } = string.Empty;
        public PaymentStatus TransactionStatus { get; set; } = PaymentStatus.Pending;
        public string? StripeSessionId { get; set; }            
        public int? CouponId { get; set; }  

        public Enrollment Enrollment { get; set; } = null!;
        public Coupon? Coupon { get; set; }
    }
}
