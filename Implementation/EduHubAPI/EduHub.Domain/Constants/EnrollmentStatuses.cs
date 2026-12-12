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
        /// <summary>Indicates that payment is pending and course access is unavailable.</summary>
        public const string PendingPayment = "PendingPayment";
        /// <summary>Indicates that the enrollment is active and access is available.</summary>
        public const string Active = "Active";
        /// <summary>Indicates that the enrollment has been completed.</summary>
        public const string Completed = "Completed";
    }
}
