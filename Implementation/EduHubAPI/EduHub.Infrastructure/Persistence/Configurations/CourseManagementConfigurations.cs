using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduHub.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).HasMaxLength(120).IsRequired();
            builder.Property(c => c.Description).HasMaxLength(500);
            builder.HasIndex(c => c.Name).IsUnique();
        }
    }

    public class SubCategoryConfiguration : IEntityTypeConfiguration<SubCategory>
    {
        public void Configure(EntityTypeBuilder<SubCategory> builder)
        {
            builder.HasKey(sc => sc.Id);
            builder.Property(sc => sc.Name).HasMaxLength(120).IsRequired();

            builder.HasOne(sc => sc.Category)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(sc => sc.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Title).HasMaxLength(200).IsRequired();
            builder.Property(c => c.ThumbnailUrl).HasMaxLength(1000);
            builder.Property(c => c.RejectionReason).HasMaxLength(1000);
            builder.Property(c => c.Price).HasPrecision(10, 2);
            builder.Property(c => c.Level).HasConversion<string>().HasMaxLength(30);
            builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(30);

            builder.HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.SubCategory)
                .WithMany(sc => sc.Courses)
                .HasForeignKey(c => c.SubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.ReviewedByAdmin)
                .WithMany()
                .HasForeignKey(c => c.ReviewedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => new { c.Status, c.SubCategoryId });
        }
    }

    public class CourseTagConfiguration : IEntityTypeConfiguration<CourseTag>
    {
        public void Configure(EntityTypeBuilder<CourseTag> builder)
        {
            builder.HasKey(t => t.TagId);
            builder.Property(t => t.TagName).HasMaxLength(60).IsRequired();

            builder.HasOne(t => t.Course)
                .WithMany(c => c.CourseTags)
                .HasForeignKey(t => t.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class ModuleConfiguration : IEntityTypeConfiguration<Module>
    {
        public void Configure(EntityTypeBuilder<Module> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Title).HasMaxLength(200).IsRequired();

            builder.HasOne(m => m.Course)
                .WithMany(c => c.Modules)
                .HasForeignKey(m => m.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Title).HasMaxLength(200).IsRequired();
            builder.Property(l => l.ContentType).HasMaxLength(50);
            builder.Property(l => l.VideoBlobName).HasMaxLength(500);

            builder.HasOne(l => l.Module)
                .WithMany(m => m.Lessons)
                .HasForeignKey(l => l.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class MaterialConfiguration : IEntityTypeConfiguration<Material>
    {
        public void Configure(EntityTypeBuilder<Material> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.FileUrl).HasMaxLength(1000).IsRequired();
            builder.Property(m => m.MaterialType).HasMaxLength(50);

            builder.HasOne(m => m.Lesson)
                .WithMany(l => l.Materials)
                .HasForeignKey(m => m.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class LessonSummaryConfiguration : IEntityTypeConfiguration<LessonSummary>
    {
        public void Configure(EntityTypeBuilder<LessonSummary> builder)
        {
            builder.HasKey(ls => ls.Id);

            builder.HasOne(ls => ls.Lesson)
                .WithOne(l => l.Summary)
                .HasForeignKey<LessonSummary>(ls => ls.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class LessonSummaryKeyPointConfiguration : IEntityTypeConfiguration<LessonSummaryKeyPoint>
    {
        public void Configure(EntityTypeBuilder<LessonSummaryKeyPoint> builder)
        {
            builder.HasKey(kp => kp.Id);
            builder.Property(kp => kp.Text).HasMaxLength(500).IsRequired();

            builder.HasOne(kp => kp.LessonSummary)
                .WithMany(ls => ls.KeyPoints)
                .HasForeignKey(kp => kp.LessonSummaryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class LessonProgressConfiguration : IEntityTypeConfiguration<LessonProgress>
    {
        public void Configure(EntityTypeBuilder<LessonProgress> builder)
        {
            builder.HasKey(lp => lp.Id);
            builder.HasIndex(lp => new { lp.StudentId, lp.LessonId }).IsUnique();

            builder.HasOne(lp => lp.Student)
                .WithMany(s => s.LessonProgresses)
                .HasForeignKey(lp => lp.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(lp => lp.Lesson)
                .WithMany()
                .HasForeignKey(lp => lp.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class BookmarkConfiguration : IEntityTypeConfiguration<Bookmark>
    {
        public void Configure(EntityTypeBuilder<Bookmark> builder)
        {
            builder.HasKey(b => b.Id);
            builder.HasIndex(b => new { b.StudentId, b.LessonId }).IsUnique();

            builder.HasOne(b => b.Student)
                .WithMany(s => s.Bookmarks)
                .HasForeignKey(b => b.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Lesson)
                .WithMany()
                .HasForeignKey(b => b.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class NoteConfiguration : IEntityTypeConfiguration<Note>
    {
        public void Configure(EntityTypeBuilder<Note> builder)
        {
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Content).HasMaxLength(2000).IsRequired();

            builder.HasOne(n => n.Student)
                .WithMany(s => s.Notes)
                .HasForeignKey(n => n.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Lesson)
                .WithMany()
                .HasForeignKey(n => n.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
    {
        public void Configure(EntityTypeBuilder<Announcement> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Title).HasMaxLength(200).IsRequired();

            builder.HasOne(a => a.Course)
                .WithMany()
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
