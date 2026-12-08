
namespace EduHub.Application.Common.DTOs
{
    /// <summary>
    /// Represents a student's course completion certificate.
    /// </summary>
    public class CertificateDto
    {
        public int CertificateId { get; set; }
        public string CertificateNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public string CertificateUrl { get; set; } = string.Empty;
    }
}
