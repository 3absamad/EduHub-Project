using EduHub.Domain.Entities.Assessments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduHub.Infrastructure.Persistence.Configurations
{
    /// <summary>Configures the <see cref="Quiz"/> entity mapping.</summary>
    public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            builder.HasKey(q => q.Id);
            builder.Property(q => q.Title).HasMaxLength(200).IsRequired();

            builder.HasOne(q => q.Lesson)
                .WithMany(l => l.Quizzes)
                .HasForeignKey(q => q.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    /// <summary>Configures the <see cref="Question"/> entity mapping.</summary>
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.Id);
            builder.Property(q => q.QuestionText).HasMaxLength(1500).IsRequired();
            builder.Property(q => q.QuestionType).HasMaxLength(50);

            builder.HasOne(q => q.Quiz)
                .WithMany(qz => qz.Questions)
                .HasForeignKey(q => q.QuizId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    /// <summary>Configures the <see cref="QuestionOption"/> entity mapping.</summary>
    public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<QuestionOption> builder)
        {
            builder.HasKey(o => o.OptionId);
            builder.Property(o => o.OptionText).HasMaxLength(1000).IsRequired();

            builder.HasOne(o => o.Question)
                .WithMany(q => q.Options)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    /// <summary>Configures the <see cref="QuizAttempt"/> entity mapping.</summary>
    public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<QuizAttempt> builder)
        {
            builder.HasKey(a => a.Id);

            builder.HasOne(a => a.Quiz)
                .WithMany(q => q.Attempts)
                .HasForeignKey(a => a.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Student)
                .WithMany(s => s.QuizAttempts)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    /// <summary>Configures the <see cref="StudentAnswer"/> entity mapping.</summary>
    public class StudentAnswerConfiguration : IEntityTypeConfiguration<StudentAnswer>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<StudentAnswer> builder)
        {
            builder.HasKey(sa => sa.AnswerId);

            builder.HasOne(sa => sa.QuizAttempt)
                .WithMany(a => a.StudentAnswers)
                .HasForeignKey(sa => sa.AttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sa => sa.Question)
                .WithMany(q => q.StudentAnswers)
                .HasForeignKey(sa => sa.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sa => sa.SelectedOption)
                .WithMany(o => o.StudentAnswers)
                .HasForeignKey(sa => sa.SelectedOptionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
