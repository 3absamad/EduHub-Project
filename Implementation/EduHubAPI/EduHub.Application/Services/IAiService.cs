using EduHub.Application.Common;
using EduHub.Application.Dtos.AiDtos;

namespace EduHub.Application.Services;

public interface IAiService
{
    Task<Result<LessonSummaryResponse>> SummarizeLessonAsync(int lessonId, CancellationToken ct = default);
    Task<Result<LessonSummaryResponse>> GetSummaryAsync(int lessonId, CancellationToken ct = default);
    Task<Result<AskResponse>> AskCourseAsync(int courseId, AskRequest request, CancellationToken ct = default);
    Task<Result<AskResponse>> SupportAskAsync(AskRequest request, CancellationToken ct = default);
    Task<Result<AiUsageResponse>> GetUsageAsync(CancellationToken ct = default);
}

public interface ISupportDocumentService
{
    Task<IReadOnlyList<SupportDocumentResponse>> ListAsync(CancellationToken ct = default);
    Task<Result<SupportDocumentResponse>> CreateAsync(SupportDocumentRequest request, CancellationToken ct = default);
    Task<Result<SupportDocumentResponse>> UpdateAsync(int id, SupportDocumentRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}