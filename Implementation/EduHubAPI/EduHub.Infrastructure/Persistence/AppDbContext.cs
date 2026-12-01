using EduHub.Domain.Entities.Assessments;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence
{
    /// <summary>
    /// Entity Framework Core database context for the EduHub platform.
    /// </summary>
    public class AppDbContext : IdentityDbContext<
        User,
        Role,
        int,
        IdentityUserClaim<int>,
        UserRole,
        IdentityUserLogin<int>,
        IdentityRoleClaim<int>,
        IdentityUserToken<int>>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="AppDbContext"/>.
        /// </summary>
        /// <param name="options">The DbContext options.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // ── User Management ──────────────────────────────────────────────────
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<PlatformSetting> PlatformSettings => Set<PlatformSetting>();
        public DbSet<SupportDocument> SupportDocuments => Set<SupportDocument>();
        public DbSet<AiUsageLog> AiUsageLogs => Set<AiUsageLog>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        // ── Course Management ────────────────────────────────────────────────
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<CourseTag> CourseTags => Set<CourseTag>();
        public DbSet<Module> Modules => Set<Module>();
        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<Material> Materials => Set<Material>();
        public DbSet<LessonSummary> LessonSummaries => Set<LessonSummary>();
        public DbSet<LessonSummaryKeyPoint> LessonSummaryKeyPoints => Set<LessonSummaryKeyPoint>();
        public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Announcement> Announcements => Set<Announcement>();

        // ── Transactions ─────────────────────────────────────────────────────
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Coupon> Coupons => Set<Coupon>();
        public DbSet<StripeEvent> StripeEvents => Set<StripeEvent>();
        public DbSet<Certificate> Certificates => Set<Certificate>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<DiscussionForum> DiscussionForums => Set<DiscussionForum>();
        public DbSet<ForumPost> ForumPosts => Set<ForumPost>();

        // ── Assessments ──────────────────────────────────────────────────────
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();

        /// <inheritdoc />
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
