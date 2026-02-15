using eCommmerce.DataAccess.EF.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCommmerce.DataAccess.EF.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Timestamp);
        builder.HasIndex(x => x.UserId);
        builder.Property(x => x.IPAddress).HasMaxLength(50);
        builder.Property(x => x.Browser).HasMaxLength(200);
        builder.Property(x => x.UserAgent).HasMaxLength(500);
        builder.Property(x => x.Url).HasMaxLength(2000);
        builder.Property(x => x.Method).HasMaxLength(10);
    }
}
