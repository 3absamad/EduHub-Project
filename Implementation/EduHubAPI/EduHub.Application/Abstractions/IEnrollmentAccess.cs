namespace EduHub.Application.Abstractions;

/// <summary>Checks active enrollment and course content access without exposing pending-payment enrollments.</summary>
public interface IEnrollmentAccess
{
    /// <summary>Returns true if the current user is an active/completed student, the course owner, or an Admin.</summary>
    Task<bool> HasContentAccessAsync(int courseId, CancellationToken ct = default);

    /// <summary>Returns true only if the specified student has an Active or Completed enrollment in the course.</summary>
    Task<bool> IsEnrolledStudentAsync(int studentId, int courseId, CancellationToken ct = default);
}
