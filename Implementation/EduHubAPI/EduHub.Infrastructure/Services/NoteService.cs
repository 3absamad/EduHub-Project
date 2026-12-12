
using EduHub.Application.Abstractions;
using EduHub.Application.Common.DTOs;
using EduHub.Application.Persistence;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services
{
    /// <summary>Manages personal student notes on course lessons.</summary>
    public class NoteService : INoteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        /// <summary>Initializes a new instance of <see cref="NoteService"/>.</summary>
        /// <param name="unitOfWork">The unit of work.</param>
        /// <param name="currentUserService">The current user service.</param>
        public NoteService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<NoteDto>> GetMyNotesAsync(
            int lessonId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            return await _unitOfWork.Repository<Note>()
                .Query()
                .Where(note =>
                    note.StudentId == studentId &&
                    note.LessonId == lessonId)
                .Select(note => new NoteDto
                {
                    Id = note.Id,
                    LessonId = note.LessonId,
                    Content = note.Content,
                    CreatedAt = note.CreatedAt,
                    UpdatedAt = note.UpdatedAt
                })
                .ToListAsync(ct);
        }

        /// <inheritdoc />
        public async Task<NoteDto> AddNoteAsync(
            int lessonId,
            string content,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Note content cannot be empty.");
            }

            var note = new Note
            {
                StudentId = studentId,
                LessonId = lessonId,
                Content = content.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Note>()
                .AddAsync(note, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            return new NoteDto
            {
                Id = note.Id,
                LessonId = note.LessonId,
                Content = note.Content,
                CreatedAt = note.CreatedAt,
                UpdatedAt = note.UpdatedAt
            };
        }

        /// <inheritdoc />
        public async Task UpdateNoteAsync(
            int noteId,
            string content,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Note content cannot be empty.");
            }

            var note = await _unitOfWork.Repository<Note>()
                .Query()
                .FirstOrDefaultAsync(
                    note => note.Id == noteId &&
                            note.StudentId == studentId,
                    ct);

            if (note == null)
            {
                throw new KeyNotFoundException("Note not found.");
            }

            note.Content = content.Trim();
            note.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Note>().Update(note);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        /// <inheritdoc />
        public async Task DeleteNoteAsync(
            int noteId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            var note = await _unitOfWork.Repository<Note>()
                .Query()
                .FirstOrDefaultAsync(
                    note => note.Id == noteId &&
                            note.StudentId == studentId,
                    ct);

            if (note == null)
            {
                throw new KeyNotFoundException("Note not found.");
            }

            _unitOfWork.Repository<Note>().Remove(note);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        private int GetStudentId()
        {
            return _currentUserService.UserId
                ?? throw new UnauthorizedAccessException(
                    "User is not authenticated.");
        }
    }
}
