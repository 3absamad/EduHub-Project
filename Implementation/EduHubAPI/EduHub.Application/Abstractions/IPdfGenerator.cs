
namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Generates PDF certificate files.
    /// </summary>
    public interface IPdfGenerator
    {
        /// <summary>Generates a course-completion certificate PDF.</summary>
        /// <param name="studentName">The certificate recipient's name.</param>
        /// <param name="courseTitle">The completed course title.</param>
        /// <param name="issueDate">The certificate issue date.</param>
        /// <param name="certificateNumber">The certificate verification number.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The generated PDF bytes.</returns>
        Task<byte[]> GenerateCertificateAsync(
            string studentName,
            string courseTitle,
            DateTime issueDate,
            string certificateNumber,
            CancellationToken ct = default);
    }
}
