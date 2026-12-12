namespace EduHub.Application.Dtos.CertificateDtos;

/// <summary>Represents a certificate returned to a client.</summary>
/// <param name="CertificateId">The certificate identifier.</param><param name="EnrollmentId">The enrollment identifier.</param><param name="CertificateNumber">The public certificate number.</param><param name="IssueDate">The issue date.</param><param name="CertificateUrl">The certificate file URL.</param><param name="CourseTitle">The course title.</param><param name="StudentName">The student name.</param>
public record CertificateResponse(int CertificateId, int EnrollmentId, string CertificateNumber, DateTime IssueDate, string CertificateUrl, string CourseTitle, string StudentName);
/// <summary>Contains the result of certificate verification.</summary>
/// <param name="IsValid">Whether the certificate is valid.</param><param name="CertificateNumber">The certificate number.</param><param name="CourseTitle">The course title.</param><param name="StudentName">The student name.</param><param name="IssueDate">The optional issue date.</param>
public record CertificateVerificationResponse(bool IsValid, string CertificateNumber, string CourseTitle, string StudentName, DateTime? IssueDate);
