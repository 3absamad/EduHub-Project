using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Constants
{
    /// <summary>
    /// Provides constants for different enrollment statuses.
    /// </summary>
    public static class EnrollmentStatuses
    {
        public const string PendingPayment = "PendingPayment"; // created at checkout, no access yet
        public const string Active = "Active";                 // free enrollment, or payment confirmed by webhook
        public const string Completed = "Completed";
    }
}
