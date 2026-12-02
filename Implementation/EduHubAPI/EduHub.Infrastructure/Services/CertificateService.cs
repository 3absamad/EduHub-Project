
using EduHub.Application.Abstractions;
using EduHub.Application.Common.DTOs;
using EduHub.Application.Persistence;
using EduHub.Domain.Entities.Assessments;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services
{
    /// <summary>
    /// Manages course completion certificates.
    /// </summary>
    public class CertificateService : ICertificateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPdfGenerator _pdfGenerator;
        private readonly ICertificateFileStorage _fileStorage;

        public CertificateService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IPdfGenerator pdfGenerator,
            ICertificateFileStorage fileStorage)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _pdfGenerator = pdfGenerator;
            _fileStorage = fileStorage;
        }

        /// <summary>
        /// Gets certificates belonging to the current student.
        /// </summary>
        public async Task<IReadOnlyList<CertificateDto>> GetMyCertificatesAsync(
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            var certificates = await _unitOfWork.Repository<Certificate>()
                .Query()
                .Include(certificate => certificate.Enrollment)
                    .ThenInclude(enrollment => enrollment.Student)
                        .ThenInclude(student => student.User)
                .Include(certificate => certificate.Enrollment)
                    .ThenInclude(enrollment => enrollment.Course)
                .Where(certificate =>
                    certificate.Enrollment.StudentId == studentId)
                .ToListAsync(ct);

            return certificates.Select(MapToDto).ToList();
        }

        /// <summary>
        /// Downloads a certificate owned by the current student.
        /// </summary>
        public async Task<byte[]> DownloadCertificateAsync(
            int certificateId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            var certificate = await _unitOfWork.Repository<Certificate>()
                .Query()
                .FirstOrDefaultAsync(
                    certificate =>
                        certificate.CertificateId == certificateId &&
                        certificate.Enrollment.StudentId == studentId,
                    ct);

            if (certificate == null)
                throw new KeyNotFoundException("Certificate not found.");

            return await _fileStorage.GetAsync(
                certificate.CertificateUrl, ct);
        }

        /// <summary>
        /// Verifies a certificate using its unique certificate number.
        /// </summary>
        public async Task<CertificateDto?> VerifyCertificateAsync(
            string certificateNumber,
            CancellationToken ct = default)
        {
            var certificate = await _unitOfWork.Repository<Certificate>()
                .Query()
                .Include(certificate => certificate.Enrollment)
                    .ThenInclude(enrollment => enrollment.Student)
                        .ThenInclude(student => student.User)
                .Include(certificate => certificate.Enrollment)
                    .ThenInclude(enrollment => enrollment.Course)
                .FirstOrDefaultAsync(
                    certificate =>
                        certificate.CertificateNumber == certificateNumber,
                    ct);

            return certificate == null ? null : MapToDto(certificate);
        }

        /// <summary>
        /// Evaluates course completion and issues a certificate if eligible.
        /// </summary>
        public async Task<CertificateDto> EvaluateCompletionAsync(
            int enrollmentId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            var enrollment = await _unitOfWork.Repository<Enrollment>()
                .Query()
                .Include(enrollment => enrollment.Student)
                    .ThenInclude(student => student.User)
                .Include(enrollment => enrollment.Course)
                .FirstOrDefaultAsync(
                    enrollment =>
                        enrollment.EnrollmentId == enrollmentId &&
                        enrollment.StudentId == studentId,
                    ct);

            if (enrollment == null)
                throw new KeyNotFoundException("Enrollment not found.");

            var existingCertificate =
                await _unitOfWork.Repository<Certificate>()
                    .Query()
                    .Include(certificate => certificate.Enrollment)
                        .ThenInclude(enrollment => enrollment.Student)
                            .ThenInclude(student => student.User)
                    .Include(certificate => certificate.Enrollment)
                        .ThenInclude(enrollment => enrollment.Course)
                    .FirstOrDefaultAsync(
                        certificate =>
                            certificate.EnrollmentId == enrollmentId,
                        ct);

            if (existingCertificate != null)
                return MapToDto(existingCertificate);

            int totalLessons = await _unitOfWork.Repository<Lesson>()
                .Query()
                .CountAsync(
                    lesson => lesson.Module.CourseId == enrollment.CourseId,
                    ct);

            int completedLessons =
                await _unitOfWork.Repository<LessonProgress>()
                    .Query()
                    .CountAsync(
                        progress =>
                            progress.StudentId == studentId &&
                            progress.Lesson.Module.CourseId == enrollment.CourseId,
                        ct);

            if (totalLessons == 0 || completedLessons < totalLessons)
            {
                throw new InvalidOperationException(
                    "You must complete all course lessons first.");
            }

            bool hasUnpassedQuiz = await _unitOfWork.Repository<Quiz>()
                .Query()
                .AnyAsync(
                    quiz =>
                        quiz.Lesson.Module.CourseId == enrollment.CourseId &&
                        !quiz.Attempts.Any(attempt =>
                            attempt.StudentId == studentId &&
                            attempt.IsPassed),
                    ct);

            if (hasUnpassedQuiz)
            {
                throw new InvalidOperationException(
                    "You must pass all course quizzes first.");
            }

            string certificateNumber = Guid.NewGuid().ToString("N");
            DateTime issueDate = DateTime.UtcNow;

            byte[] pdf = await _pdfGenerator.GenerateCertificateAsync(
                enrollment.Student.User.FullName,
                enrollment.Course.Title,
                issueDate,
                certificateNumber,
                ct);

            string fileName = $"Certificate_{certificateNumber}.pdf";

            string savedFileName = await _fileStorage.SaveAsync(
                fileName, pdf, ct);

            var certificate = new Certificate
            {
                EnrollmentId = enrollmentId,
                CertificateNumber = certificateNumber,
                IssueDate = issueDate,
                CertificateUrl = savedFileName
            };

            await _unitOfWork.Repository<Certificate>()
                .AddAsync(certificate, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            return new CertificateDto
            {
                CertificateId = certificate.CertificateId,
                CertificateNumber = certificate.CertificateNumber,
                StudentName = enrollment.Student.User.FullName,
                CourseTitle = enrollment.Course.Title,
                IssueDate = certificate.IssueDate,
                CertificateUrl = certificate.CertificateUrl
            };
        }

        private int GetStudentId()
        {
            return _currentUserService.UserId
                ?? throw new UnauthorizedAccessException(
                    "User is not authenticated.");
        }

        private static CertificateDto MapToDto(Certificate certificate)
        {
            return new CertificateDto
            {
                CertificateId = certificate.CertificateId,
                CertificateNumber = certificate.CertificateNumber,
                StudentName = certificate.Enrollment.Student.User.FullName,
                CourseTitle = certificate.Enrollment.Course.Title,
                IssueDate = certificate.IssueDate,
                CertificateUrl = certificate.CertificateUrl
            };
        }
    }
}
