using EduHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a discount coupon.</summary>
    public class Coupon
    {
        /// <summary>Gets or sets the coupon identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the coupon code.</summary>
        public string Code { get; set; } = string.Empty;
        /// <summary>Gets or sets the discount type.</summary>
        public DiscountType DiscountType { get; set; }
        /// <summary>Gets or sets the discount value.</summary>
        public decimal Value { get; set; }
        /// <summary>Gets or sets the expiration date.</summary>
        public DateTime? ExpiresAt { get; set; }
        /// <summary>Gets or sets the maximum number of uses.</summary>
        public int? MaxUses { get; set; }
        /// <summary>Gets or sets the number of times the coupon has been used.</summary>
        public int UsedCount { get; set; }
        /// <summary>Gets or sets whether the coupon is active.</summary>
        public bool IsActive { get; set; } = true;
        /// <summary>Gets or sets the optional course identifier to which the coupon applies.</summary>
        public int? CourseId { get; set; }
    }
}
