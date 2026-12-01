
using EduHub.Application.Abstractions;
using EduHub.Application.Common.DTOs;
using EduHub.Application.Persistence;
using EduHub.Domain.Entities.Assessments;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services
{
    public class QuizService : IQuizService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public QuizService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<int> CreateQuizAsync(
            int lessonId,
            CreateQuizDto dto,
            CancellationToken ct = default)
        {
            int instructorId = GetCurrentUserId();

            ValidateQuiz(dto);

            var lesson = await _unitOfWork.Repository<Lesson>().Query()
                .Include(lesson => lesson.Module)
                .ThenInclude(module => module.Course)
                .FirstOrDefaultAsync(lesson => lesson.Id == lessonId, ct);

            if (lesson == null)
                throw new KeyNotFoundException("Lesson not found.");

            if (lesson.Module.Course.InstructorId != instructorId)
                throw new UnauthorizedAccessException("You are not the course instructor.");

            var quiz = new Quiz
            {
                LessonId = lessonId,
                Title = dto.Title,
                PassingScore = dto.PassingScore,
                Questions = dto.Questions.Select(question => new Question
                {
                    QuestionText = question.QuestionText,
                    QuestionType = question.QuestionType,
                    Points = question.Points,
                    Options = question.Options.Select(option => new QuestionOption
                    {
                        OptionText = option.OptionText,
                        IsCorrect = option.IsCorrect
                    }).ToList()
                }).ToList()
            };

            await _unitOfWork.Repository<Quiz>().AddAsync(quiz, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return quiz.Id;
        }

        public async Task UpdateQuizAsync(
            int quizId,
            CreateQuizDto dto,
            CancellationToken ct = default)
        {
            int instructorId = GetCurrentUserId();

            ValidateQuiz(dto);

            var quiz = await _unitOfWork.Repository<Quiz>().Query()
                .Include(quiz => quiz.Lesson)
                .ThenInclude(lesson => lesson.Module)
                .ThenInclude(module => module.Course)
                .FirstOrDefaultAsync(quiz => quiz.Id == quizId, ct);

            if (quiz == null)
                throw new KeyNotFoundException("Quiz not found.");

            if (quiz.Lesson.Module.Course.InstructorId != instructorId)
                throw new UnauthorizedAccessException("You are not the course instructor.");

            var oldQuestions = await _unitOfWork.Repository<Question>().Query()
                .Where(question => question.QuizId == quizId)
                .ToListAsync(ct);

            foreach (var question in oldQuestions)
            {
                _unitOfWork.Repository<Question>().Remove(question);
            }

            quiz.Title = dto.Title;
            quiz.PassingScore = dto.PassingScore;

            _unitOfWork.Repository<Quiz>().Update(quiz);

            foreach (var questionDto in dto.Questions)
            {
                var question = new Question
                {
                    QuizId = quizId,
                    QuestionText = questionDto.QuestionText,
                    QuestionType = questionDto.QuestionType,
                    Points = questionDto.Points,
                    Options = questionDto.Options.Select(option => new QuestionOption
                    {
                        OptionText = option.OptionText,
                        IsCorrect = option.IsCorrect
                    }).ToList()
                };

                await _unitOfWork.Repository<Question>().AddAsync(question, ct);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task DeleteQuizAsync(
            int quizId,
            CancellationToken ct = default)
        {
            int instructorId = GetCurrentUserId();

            var quiz = await _unitOfWork.Repository<Quiz>().Query()
                .Include(quiz => quiz.Lesson)
                .ThenInclude(lesson => lesson.Module)
                .ThenInclude(module => module.Course)
                .FirstOrDefaultAsync(quiz => quiz.Id == quizId, ct);

            if (quiz == null)
                throw new KeyNotFoundException("Quiz not found.");

            if (quiz.Lesson.Module.Course.InstructorId != instructorId)
                throw new UnauthorizedAccessException("You are not the course instructor.");

            _unitOfWork.Repository<Quiz>().Remove(quiz);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<QuizForStudentDto> GetQuizAsync(
            int quizId,
            CancellationToken ct = default)
        {
            var quiz = await _unitOfWork.Repository<Quiz>().Query()
                .Include(quiz => quiz.Questions)
                .ThenInclude(question => question.Options)
                .FirstOrDefaultAsync(quiz => quiz.Id == quizId, ct);

            if (quiz == null)
                throw new KeyNotFoundException("Quiz not found.");

            return new QuizForStudentDto
            {
                Id = quiz.Id,
                Title = quiz.Title,
                PassingScore = quiz.PassingScore,
                Questions = quiz.Questions.Select(question =>
                    new QuizQuestionForStudentDto
                    {
                        Id = question.Id,
                        QuestionText = question.QuestionText,
                        QuestionType = question.QuestionType,
                        Points = question.Points,
                        Options = question.Options.Select(option =>
                            new QuizOptionForStudentDto
                            {
                                OptionId = option.OptionId,
                                OptionText = option.OptionText
                            }).ToList()
                    }).ToList()
            };
        }

        public async Task<QuizResultDto> SubmitAsync(
            int quizId,
            SubmitQuizDto dto,
            CancellationToken ct = default)
        {
            int studentId = GetCurrentUserId();

            var quiz = await _unitOfWork.Repository<Quiz>().Query()
                .Include(quiz => quiz.Questions)
                .ThenInclude(question => question.Options)
                .FirstOrDefaultAsync(quiz => quiz.Id == quizId, ct);

            if (quiz == null)
                throw new KeyNotFoundException("Quiz not found.");

            if (dto.Answers == null ||
                dto.Answers.Count == 0 ||
                dto.Answers.Count != quiz.Questions.Count)
            {
                throw new ArgumentException("All questions must be answered.");
            }

            if (dto.Answers.Select(answer => answer.QuestionId).Distinct().Count()
                != dto.Answers.Count)
            {
                throw new ArgumentException("Duplicate question answers are not allowed.");
            }

            int totalPoints = quiz.Questions.Sum(question => question.Points);
            int earnedPoints = 0;

            var studentAnswers = new List<StudentAnswer>();

            foreach (var question in quiz.Questions)
            {
                var answer = dto.Answers.FirstOrDefault(
                    answer => answer.QuestionId == question.Id);

                if (answer == null)
                    throw new ArgumentException("All questions must be answered.");

                var selectedOption = question.Options.FirstOrDefault(
                    option => option.OptionId == answer.SelectedOptionId);

                if (selectedOption == null)
                    throw new ArgumentException("Invalid answer option.");

                if (selectedOption.IsCorrect)
                    earnedPoints += question.Points;

                studentAnswers.Add(new StudentAnswer
                {
                    QuestionId = question.Id,
                    SelectedOptionId = selectedOption.OptionId
                });
            }

            int score = totalPoints > 0
                ? (int)Math.Round((double)earnedPoints / totalPoints * 100)
                : 0;

            var attempt = new QuizAttempt
            {
                QuizId = quizId,
                StudentId = studentId,
                AttemptDate = DateTime.UtcNow,
                Score = score,
                IsPassed = score >= quiz.PassingScore,
                StudentAnswers = studentAnswers
            };

            await _unitOfWork.Repository<QuizAttempt>().AddAsync(attempt, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return new QuizResultDto
            {
                QuizAttemptId = attempt.Id,
                Score = attempt.Score,
                IsPassed = attempt.IsPassed
            };
        }

        private void ValidateQuiz(CreateQuizDto dto)
        {
            if (dto.PassingScore < 0 || dto.PassingScore > 100)
                throw new ArgumentException("Passing score must be between 0 and 100.");

            if (dto.Questions == null || dto.Questions.Count == 0)
                throw new ArgumentException("Quiz must contain questions.");

            foreach (var question in dto.Questions)
            {
                if (question.Options == null ||
                    !question.Options.Any(option => option.IsCorrect))
                {
                    throw new ArgumentException(
                        "Every question must have at least one correct answer.");
                }
            }
        }

        private int GetCurrentUserId()
        {
            return _currentUserService.UserId
                ?? throw new UnauthorizedAccessException("User is not authenticated.");
        }
    }
}
