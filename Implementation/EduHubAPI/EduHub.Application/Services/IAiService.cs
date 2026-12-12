using EduHub.Application.Common;
using EduHub.Application.Dtos.AiDtos;

namespace EduHub.Application.Services;

/// <summary>Provides artificial intelligence features for course content and support.</summary>
public interface IAiService
{
    /// <summary>Generates a summary for a lesson.</summary>
    /// <param name="lessonId">The lesson identifier.</param><param name="ct">A cancellation token.</param>
    Task<Result<LessonSummaryResponse>> SummarizeLessonAsync(int lessonId, CancellationToken ct = default);
    /// <summary>Gets the saved summary for a lesson.</summary>
    /// <param name="lessonId">The lesson identifier.</param><param name="ct">A cancellation token.</param>
    Task<Result<LessonSummaryResponse>> GetSummaryAsync(int lessonId, CancellationToken ct = default);
    /// <summary>Answers a question using course content.</summary>
    /// <param name="courseId">The course identifier.</param><param name="request">The question request.</param><param name="ct">A cancellation token.</param>
    Task<Result<AskResponse>> AskCourseAsync(int courseId, AskRequest request, CancellationToken ct = default);
    /// <summary>Answers a general support question.</summary>
    /// <param name="request">The support question request.</param><param name="ct">A cancellation token.</param>
    Task<Result<AskResponse>> SupportAskAsync(AskRequest request, CancellationToken ct = default);
    /// <summary>Gets AI usage information for the current user.</summary>
    /// <param name="ct">A cancellation token.</param>
    Task<Result<AiUsageResponse>> GetUsageAsync(CancellationToken ct = default);
}

/// <summary>Manages documents used by the support assistant.</summary>
public interface ISupportDocumentService
{
    /// <summary>Lists available support documents.</summary>
    /// <param name="ct">A cancellation token.</param>
    Task<IReadOnlyList<SupportDocumentResponse>> ListAsync(CancellationToken ct = default);
    /// <summary>Creates a support document.</summary>
    /// <param name="request">The document data.</param><param name="ct">A cancellation token.</param>
    Task<Result<SupportDocumentResponse>> CreateAsync(SupportDocumentRequest request, CancellationToken ct = default);
    /// <summary>Updates a support document.</summary>
    /// <param name="id">The document identifier.</param><param name="request">The updated document data.</param><param name="ct">A cancellation token.</param>
    Task<Result<SupportDocumentResponse>> UpdateAsync(int id, SupportDocumentRequest request, CancellationToken ct = default);
    /// <summary>Deletes a support document.</summary>
    /// <param name="id">The document identifier.</param><param name="ct">A cancellation token.</param>
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
