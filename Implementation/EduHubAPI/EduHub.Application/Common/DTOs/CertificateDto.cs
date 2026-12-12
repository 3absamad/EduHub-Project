
namespace EduHub.Application.Common.DTOs
{
    /// <summary>
    /// Represents a student's course completion certificate.
    /// </summary>
    public class CertificateDto
    {
        /// <summary>Gets or sets the certificate identifier.</summary>
        public int CertificateId { get; set; }
        /// <summary>Gets or sets the public certificate number.</summary>
        public string CertificateNumber { get; set; } = string.Empty;
        /// <summary>Gets or sets the student's display name.</summary>
        public string StudentName { get; set; } = string.Empty;
        /// <summary>Gets or sets the completed course title.</summary>
        public string CourseTitle { get; set; } = string.Empty;
        /// <summary>Gets or sets the certificate issue date.</summary>
        public DateTime IssueDate { get; set; }
        /// <summary>Gets or sets the certificate file URL.</summary>
        public string CertificateUrl { get; set; } = string.Empty;
    }
}
