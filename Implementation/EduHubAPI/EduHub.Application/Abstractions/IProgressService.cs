
namespace EduHub.Application.Abstractions
{
    public interface IProgressService
    {
        Task<decimal> GetCourseProgressAsync(
            int courseId,
            CancellationToken ct = default);

        Task MarkCompleteAsync(
            int lessonId,
            CancellationToken ct = default);
    }
}
