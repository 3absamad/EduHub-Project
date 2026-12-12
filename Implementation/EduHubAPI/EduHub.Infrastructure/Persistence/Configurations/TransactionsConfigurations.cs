using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduHub.Infrastructure.Persistence.Configurations
{
    /// <summary>Configures the <see cref="Enrollment"/> entity mapping.</summary>
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => e.EnrollmentId);
            builder.Property(e => e.ProgressPercentage).HasPrecision(5, 2);
            builder.Property(e => e.Status).HasMaxLength(30).IsRequired();

            builder.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();

            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    /// <summary>Configures the <see cref="Payment"/> entity mapping.</summary>
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.PaymentId);
            builder.Property(p => p.Amount).HasPrecision(10, 2);
            builder.Property(p => p.Currency).HasMaxLength(10).IsRequired();
            builder.Property(p => p.PaymentMethod).HasMaxLength(50);
            builder.Property(p => p.TransactionStatus).HasConversion<string>().HasMaxLength(30);
            builder.Property(p => p.StripeSessionId).HasMaxLength(255);

            builder.HasOne(p => p.Enrollment)
                .WithOne(e => e.Payment)
                .HasForeignKey<Payment>(p => p.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Coupon)
                .WithMany()
                .HasForeignKey(p => p.CouponId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    /// <summary>Configures the <see cref="Coupon"/> entity mapping.</summary>
    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
            builder.Property(c => c.DiscountType).HasConversion<string>().HasMaxLength(20);
            builder.Property(c => c.Value).HasPrecision(10, 2);

            builder.HasIndex(c => c.Code).IsUnique();
        }
    }

    /// <summary>Configures the <see cref="StripeEvent"/> entity mapping.</summary>
    public class StripeEventConfiguration : IEntityTypeConfiguration<StripeEvent>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<StripeEvent> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.EventId).HasMaxLength(255).IsRequired();
            builder.Property(s => s.Type).HasMaxLength(100).IsRequired();

            builder.HasIndex(s => s.EventId).IsUnique();
        }
    }

    /// <summary>Configures the <see cref="Certificate"/> entity mapping.</summary>
    public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Certificate> builder)
        {
            builder.HasKey(c => c.CertificateId);
            builder.Property(c => c.CertificateNumber).HasMaxLength(64).IsRequired();
            builder.Property(c => c.CertificateUrl).HasMaxLength(1000);

            builder.HasIndex(c => c.CertificateNumber).IsUnique();

            builder.HasOne(c => c.Enrollment)
                .WithOne(e => e.Certificate)
                .HasForeignKey<Certificate>(c => c.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    /// <summary>Configures the <see cref="Review"/> entity mapping.</summary>
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.ReviewId);
            builder.Property(r => r.Comment).HasMaxLength(2000);

            builder.HasIndex(r => new { r.CourseId, r.StudentId }).IsUnique();

            builder.HasOne(r => r.Course)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Student)
                .WithMany(s => s.Reviews)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    /// <summary>Configures the <see cref="DiscussionForum"/> entity mapping.</summary>
    public class DiscussionForumConfiguration : IEntityTypeConfiguration<DiscussionForum>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<DiscussionForum> builder)
        {
            builder.HasKey(f => f.ForumId);
            builder.Property(f => f.Topic).HasMaxLength(200).IsRequired();

            builder.HasOne(f => f.Course)
                .WithMany(c => c.DiscussionForums)
                .HasForeignKey(f => f.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    /// <summary>Configures the <see cref="ForumPost"/> entity mapping.</summary>
    public class ForumPostConfiguration : IEntityTypeConfiguration<ForumPost>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<ForumPost> builder)
        {
            builder.HasKey(p => p.PostId);

            builder.HasOne(p => p.Forum)
                .WithMany(f => f.Posts)
                .HasForeignKey(p => p.ForumId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.User)
                .WithMany(u => u.ForumPosts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
