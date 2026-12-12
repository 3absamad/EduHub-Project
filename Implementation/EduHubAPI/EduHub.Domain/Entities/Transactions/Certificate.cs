using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a certificate awarded for course completion.</summary>
    public class Certificate
    {
        /// <summary>Gets or sets the certificate identifier.</summary>
        public int CertificateId { get; set; }
        /// <summary>Gets or sets the related enrollment identifier.</summary>
        public int EnrollmentId { get; set; }
        /// <summary>Gets or sets the public certificate number.</summary>
        public string CertificateNumber { get; set; } = string.Empty;
        /// <summary>Gets or sets the certificate issue date.</summary>
        public DateTime IssueDate { get; set; }
        /// <summary>Gets or sets the certificate file URL.</summary>
        public string CertificateUrl { get; set; } = string.Empty;

        /// <summary>Gets or sets the enrollment associated with the certificate.</summary>
        public Enrollment Enrollment { get; set; } = null!;
    }
}
