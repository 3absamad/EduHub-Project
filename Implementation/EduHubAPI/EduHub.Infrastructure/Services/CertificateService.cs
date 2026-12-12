
using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.CertificateDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.Assessments;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EduHub.Infrastructure.Services;

/// <summary>Creates, retrieves, verifies, and stores course completion certificates.</summary>
/// <param name="unitOfWork">The unit-of-work instance.</param>
/// <param name="currentUser">The current-user service.</param>
/// <param name="environment">The hosting environment.</param>
/// <param name="enrollmentAccess">The enrollment access service.</param>
public sealed class CertificateService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IWebHostEnvironment environment,
    IEnrollmentAccess enrollmentAccess)
    : EduHub.Application.Services.ICertificateService
{
    /// <inheritdoc />
    public async Task<Result<CertificateResponse>> EvaluateCompletionAsync(int courseId, CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<CertificateResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");

        if (!await enrollmentAccess.IsEnrolledStudentAsync(currentUser.UserId.Value, courseId, ct))
            return Result<CertificateResponse>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");

        var enrollment = await unitOfWork.Repository<Enrollment>().Query()
            .Include(e => e.Course)
            .Include(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.StudentId == currentUser.UserId.Value, ct);

        if (enrollment is null)
            return Result<CertificateResponse>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");

        var existing = await unitOfWork.Repository<Certificate>().Query()
            .Include(c => c.Enrollment).ThenInclude(e => e.Course)
            .Include(c => c.Enrollment).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.EnrollmentId == enrollment.EnrollmentId, ct);

        if (existing is not null)
            return Result<CertificateResponse>.Success(ToResponse(existing));

        var lessonIds = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.Module.CourseId == courseId)
            .Select(l => l.Id)
            .ToListAsync(ct);

        var completedIds = await unitOfWork.Repository<LessonProgress>().Query()
            .Where(p => p.StudentId == enrollment.StudentId && lessonIds.Contains(p.LessonId))
            .Select(p => p.LessonId)
            .ToListAsync(ct);

        if (lessonIds.Count == 0 || completedIds.Count != lessonIds.Count)
            return Result<CertificateResponse>.Fail(ErrorType.Forbidden, "Complete all course lessons before requesting a certificate.");

        var quizIds = await unitOfWork.Repository<Quiz>().Query()
            .Where(q => q.Lesson.Module.CourseId == courseId && q.IsPublished)
            .Select(q => q.Id)
            .ToListAsync(ct);

        foreach (var quizId in quizIds)
        {
            var passed = await unitOfWork.Repository<QuizAttempt>().Query()
                .AnyAsync(a => a.QuizId == quizId && a.StudentId == enrollment.StudentId && a.IsPassed, ct);

            if (!passed)
                return Result<CertificateResponse>.Fail(ErrorType.Forbidden, "Pass all course quizzes before requesting a certificate.");
        }

        var number = $"EDU-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        var issueDate = DateTime.UtcNow;

        var folder = GetCertificatesFolder();
        Directory.CreateDirectory(folder);

        var fileName = $"{number}.pdf";
        var fullPath = Path.Combine(folder, fileName);

        QuestPDF.Settings.License = LicenseType.Community;

        var pdfBytes = Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A4.Landscape());
            page.Margin(45);
            page.PageColor(Colors.White);

            page.Content().Border(5).BorderColor(Colors.Blue.Darken2).Padding(35).Column(column =>
            {
                column.Item().AlignCenter().Text("EduHub").FontSize(24).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().PaddingTop(25).AlignCenter().Text("CERTIFICATE OF COMPLETION").FontSize(30).Bold();
                column.Item().PaddingTop(20).AlignCenter().Text("This certificate is proudly presented to").FontSize(16);
                column.Item().PaddingTop(12).AlignCenter().Text(enrollment.Student.User.FullName).FontSize(28).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().PaddingTop(12).AlignCenter().Text("For successfully completing the course").FontSize(16);
                column.Item().PaddingTop(8).AlignCenter().Text(enrollment.Course.Title).FontSize(22).Bold();
                column.Item().PaddingTop(25).AlignCenter().Text($"Issued on {issueDate:dd MMMM yyyy}  |  Certificate No: {number}").FontSize(11);
            });
        })).GeneratePdf();

        await File.WriteAllBytesAsync(fullPath, pdfBytes, ct);

        var certificate = new Certificate
        {
            EnrollmentId = enrollment.EnrollmentId,
            CertificateNumber = number,
            IssueDate = issueDate,
            CertificateUrl = $"/certificates/{fileName}"
        };

        await unitOfWork.Repository<Certificate>().AddAsync(certificate, ct);
        await unitOfWork.SaveChangesAsync(ct);

        certificate.Enrollment = enrollment;

        return Result<CertificateResponse>.Success(ToResponse(certificate));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<CertificateResponse>>> GetMineAsync(CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<IReadOnlyList<CertificateResponse>>.Fail(ErrorType.Unauthorized, "Authentication is required.");

        var items = await unitOfWork.Repository<Certificate>().Query()
            .Include(c => c.Enrollment).ThenInclude(e => e.Course)
            .Include(c => c.Enrollment).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .Where(c => c.Enrollment.StudentId == currentUser.UserId.Value)
            .ToListAsync(ct);

        return Result<IReadOnlyList<CertificateResponse>>.Success(items.Select(ToResponse).ToList());
    }

    /// <inheritdoc />
    public async Task<Result<CertificateResponse>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<CertificateResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");

        var item = await unitOfWork.Repository<Certificate>().Query()
            .Include(c => c.Enrollment).ThenInclude(e => e.Course)
            .Include(c => c.Enrollment).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.CertificateId == id && c.Enrollment.StudentId == currentUser.UserId.Value, ct);

        return item is null
            ? Result<CertificateResponse>.Fail(ErrorType.NotFound, "Certificate not found.")
            : Result<CertificateResponse>.Success(ToResponse(item));
    }

    /// <inheritdoc />
    public async Task<Result<string>> DownloadAsync(int id, CancellationToken ct = default)
    {
        var result = await GetByIdAsync(id, ct);

        if (!result.IsSuccess)
            return Result<string>.Fail(result.Type!.Value, result.Error);

        var fileName = Path.GetFileName(result.Value!.CertificateUrl);
        var path = Path.Combine(GetCertificatesFolder(), fileName);

        if (File.Exists(path))
            return Result<string>.Success(path);

        var legacyPath = Path.Combine(
            environment.ContentRootPath,
            "wwwroot",
            result.Value.CertificateUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

        return File.Exists(legacyPath)
            ? Result<string>.Success(legacyPath)
            : Result<string>.Fail(ErrorType.NotFound, "Certificate PDF file was not found.");
    }

    private static string GetCertificatesFolder() =>
        Path.Combine(AppContext.BaseDirectory, "certificates");

    /// <inheritdoc />
    public async Task<Result<CertificateVerificationResponse>> VerifyAsync(string code, CancellationToken ct = default)
    {
        var item = await unitOfWork.Repository<Certificate>().Query()
            .Include(c => c.Enrollment).ThenInclude(e => e.Course)
            .Include(c => c.Enrollment).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.CertificateNumber == code, ct);

        if (item is null)
            return Result<CertificateVerificationResponse>.Success(
                new(false, code, string.Empty, string.Empty, null));

        return Result<CertificateVerificationResponse>.Success(
            new(
                true,
                item.CertificateNumber,
                item.Enrollment.Course.Title,
                item.Enrollment.Student.User.FullName,
                item.IssueDate));
    }

    private static CertificateResponse ToResponse(Certificate c) =>
        new(
            c.CertificateId,
            c.EnrollmentId,
            c.CertificateNumber,
            c.IssueDate,
            c.CertificateUrl,
            c.Enrollment.Course.Title,
            c.Enrollment.Student.User.FullName);
}
