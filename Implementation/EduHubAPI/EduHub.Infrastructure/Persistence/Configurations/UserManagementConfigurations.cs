using EduHub.Domain.Entities.UserManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduHub.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Ignore(u => u.UserId);
            builder.Ignore(u => u.FullName);

            builder.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(u => u.LastName).HasMaxLength(100).IsRequired();
            builder.Property(u => u.Bio).HasMaxLength(2000);
            builder.Property(u => u.ProfilePictureUrl).HasMaxLength(1000);
        }
    }

    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.InstructorId);
            builder.Property(i => i.InstructorId).ValueGeneratedNever();
            builder.Property(i => i.Qualifications).HasMaxLength(1000);
            builder.Property(i => i.Rating).HasPrecision(3, 2);

            builder.HasOne(i => i.User)
                .WithOne(u => u.InstructorProfile)
                .HasForeignKey<Instructor>(i => i.InstructorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.StudentId);
            builder.Property(s => s.StudentId).ValueGeneratedNever();
            builder.Property(s => s.EducationLevel).HasMaxLength(100);

            builder.HasOne(s => s.User)
                .WithOne(u => u.StudentProfile)
                .HasForeignKey<Student>(s => s.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Title).HasMaxLength(200).IsRequired();
            builder.Property(n => n.Message).HasMaxLength(1000).IsRequired();
            builder.Property(n => n.Link).HasMaxLength(500);
            builder.Property(n => n.Type).HasMaxLength(50).IsRequired();

            builder.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt });
        }
    }

    public class PlatformSettingConfiguration : IEntityTypeConfiguration<PlatformSetting>
    {
        public void Configure(EntityTypeBuilder<PlatformSetting> builder)
        {
            builder.HasKey(p => p.Key);
            builder.Property(p => p.Key).HasMaxLength(100);
            builder.Property(p => p.Value).HasMaxLength(2000).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(500);
        }
    }

    public class SupportDocumentConfiguration : IEntityTypeConfiguration<SupportDocument>
    {
        public void Configure(EntityTypeBuilder<SupportDocument> builder)
        {
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Title).HasMaxLength(200).IsRequired();
        }
    }

    public class AiUsageLogConfiguration : IEntityTypeConfiguration<AiUsageLog>
    {
        public void Configure(EntityTypeBuilder<AiUsageLog> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Feature).HasMaxLength(50).IsRequired();
            builder.HasIndex(a => new { a.UserId, a.Feature, a.CreatedAt });
        }
    }
}
