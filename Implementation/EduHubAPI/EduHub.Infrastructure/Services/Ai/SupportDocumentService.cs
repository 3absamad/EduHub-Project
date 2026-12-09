using EduHub.Application.Common;
using EduHub.Application.Dtos.AiDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services.Ai;

/// <summary>Manages support documents used by the AI assistant.</summary>
/// <param name="uow">The unit-of-work instance.</param>
public sealed class SupportDocumentService(IUnitOfWork uow) : ISupportDocumentService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<SupportDocumentResponse>> ListAsync(CancellationToken ct = default) =>
        await uow.Repository<SupportDocument>().Query().OrderBy(d => d.Title)
            .Select(d => new SupportDocumentResponse(d.Id, d.Title, d.Content, d.IsApproved, d.UpdatedAt))
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<Result<SupportDocumentResponse>> CreateAsync(SupportDocumentRequest request, CancellationToken ct = default)
    {
        var doc = new SupportDocument
        {
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            IsApproved = request.IsApproved,
            UpdatedAt = DateTime.UtcNow
        };
        await uow.Repository<SupportDocument>().AddAsync(doc, ct);
        await uow.SaveChangesAsync(ct);
        return Result<SupportDocumentResponse>.Success(ToResponse(doc));
    }

    /// <inheritdoc />
    public async Task<Result<SupportDocumentResponse>> UpdateAsync(int id, SupportDocumentRequest request, CancellationToken ct = default)
    {
        var repo = uow.Repository<SupportDocument>();
        var doc = await repo.GetByIdAsync(id, ct);
        if (doc is null) return Result<SupportDocumentResponse>.Fail(ErrorType.NotFound, "Support document was not found.");

        doc.Title = request.Title.Trim();
        doc.Content = request.Content.Trim();
        doc.IsApproved = request.IsApproved;
        doc.UpdatedAt = DateTime.UtcNow;
        repo.Update(doc);
        await uow.SaveChangesAsync(ct);
        return Result<SupportDocumentResponse>.Success(ToResponse(doc));
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var repo = uow.Repository<SupportDocument>();
        var doc = await repo.GetByIdAsync(id, ct);
        if (doc is null) return Result.Fail(ErrorType.NotFound, "Support document was not found.");

        repo.Remove(doc);
        await uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    private static SupportDocumentResponse ToResponse(SupportDocument d) => new(d.Id, d.Title, d.Content, d.IsApproved, d.UpdatedAt);
}
