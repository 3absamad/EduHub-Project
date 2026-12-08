namespace EduHub.Application.Dtos.CertificateDtos;

public record CertificateResponse(int CertificateId, int EnrollmentId, string CertificateNumber, DateTime IssueDate, string CertificateUrl, string CourseTitle, string StudentName);
public record CertificateVerificationResponse(bool IsValid, string CertificateNumber, string CourseTitle, string StudentName, DateTime? IssueDate);
