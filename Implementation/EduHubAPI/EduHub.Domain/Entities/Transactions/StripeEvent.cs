using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a processed Stripe webhook event.</summary>
    public class StripeEvent
    {
        /// <summary>Gets or sets the local event identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the Stripe event identifier.</summary>
        public string EventId { get; set; } = string.Empty;
        /// <summary>Gets or sets the Stripe event type.</summary>
        public string Type { get; set; } = string.Empty;
        /// <summary>Gets or sets when the event was processed.</summary>
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}
