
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

        // User Management
        /// <summary>Gets the student profiles.</summary>
        public DbSet<Student> Students => Set<Student>();
        /// <summary>Gets the instructor profiles.</summary>
        public DbSet<Instructor> Instructors => Set<Instructor>();
        /// <summary>Gets the notifications.</summary>
        public DbSet<Notification> Notifications => Set<Notification>();
        /// <summary>Gets the platform settings.</summary>
        public DbSet<PlatformSetting> PlatformSettings => Set<PlatformSetting>();
        /// <summary>Gets the support documents.</summary>
        public DbSet<SupportDocument> SupportDocuments => Set<SupportDocument>();
        /// <summary>Gets the AI usage logs.</summary>
        public DbSet<AiUsageLog> AiUsageLogs => Set<AiUsageLog>();
        /// <summary>Gets the refresh tokens.</summary>
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        // Course Management
        /// <summary>Gets the course categories.</summary>
        public DbSet<Category> Categories => Set<Category>();
        /// <summary>Gets the course subcategories.</summary>
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        /// <summary>Gets the courses.</summary>
        public DbSet<Course> Courses => Set<Course>();
        /// <summary>Gets the course tags.</summary>
        public DbSet<CourseTag> CourseTags => Set<CourseTag>();
        /// <summary>Gets the course modules.</summary>
        public DbSet<Module> Modules => Set<Module>();
        /// <summary>Gets the lessons.</summary>
        public DbSet<Lesson> Lessons => Set<Lesson>();
        /// <summary>Gets lesson materials.</summary>
        public DbSet<Material> Materials => Set<Material>();
        /// <summary>Gets lesson summaries.</summary>
        public DbSet<LessonSummary> LessonSummaries => Set<LessonSummary>();
        /// <summary>Gets lesson summary key points.</summary>
        public DbSet<LessonSummaryKeyPoint> LessonSummaryKeyPoints => Set<LessonSummaryKeyPoint>();
        /// <summary>Gets lesson progress records.</summary>
        public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
        /// <summary>Gets lesson bookmarks.</summary>
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
        /// <summary>Gets lesson notes.</summary>
        public DbSet<Note> Notes => Set<Note>();
        /// <summary>Gets course announcements.</summary>
        public DbSet<Announcement> Announcements => Set<Announcement>();

        // Transactions
        /// <summary>Gets course enrollments.</summary>
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        /// <summary>Gets payments.</summary>
        public DbSet<Payment> Payments => Set<Payment>();
        /// <summary>Gets coupons.</summary>
        public DbSet<Coupon> Coupons => Set<Coupon>();
        /// <summary>Gets processed Stripe events.</summary>
        public DbSet<StripeEvent> StripeEvents => Set<StripeEvent>();
        /// <summary>Gets certificates.</summary>
        public DbSet<Certificate> Certificates => Set<Certificate>();
        /// <summary>Gets course reviews.</summary>
        public DbSet<Review> Reviews => Set<Review>();
        /// <summary>Gets discussion forums.</summary>
        public DbSet<DiscussionForum> DiscussionForums => Set<DiscussionForum>();
        /// <summary>Gets discussion forum posts.</summary>
        public DbSet<ForumPost> ForumPosts => Set<ForumPost>();

        // Assessments
        /// <summary>Gets quizzes.</summary>
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        /// <summary>Gets quiz questions.</summary>
        public DbSet<Question> Questions => Set<Question>();
        /// <summary>Gets quiz answer options.</summary>
        public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
        /// <summary>Gets quiz attempts.</summary>
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        /// <summary>Gets submitted student answers.</summary>
        public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();

        /// <inheritdoc />
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
