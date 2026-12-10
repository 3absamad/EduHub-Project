using EduHub.Domain.Entities.UserManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Infrastructure.Persistence.Configurations
{
    /// <summary>Configures the <see cref="RefreshToken"/> entity mapping.</summary>
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<RefreshToken> b)
        {
            b.Property(t => t.TokenHash).HasMaxLength(64).IsRequired();
            b.Property(t => t.CreatedByIp).HasMaxLength(45);
            b.Property(t => t.RevokedByIp).HasMaxLength(45);
            b.HasIndex(t => t.TokenHash).IsUnique();
            b.HasIndex(t => new { t.UserId, t.RevokedAt });
            b.HasOne(t => t.User).WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
