using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentusTechExam.Infrastructure.Persistence.Models;

namespace VentusTechExam.Infrastructure.Persistence.Configurations;

public class TaskStatusAuditConfiguration : IEntityTypeConfiguration<TaskStatusAudit>
{
    public void Configure(EntityTypeBuilder<TaskStatusAudit> builder)
    {
        builder.ToTable("TaskStatusAudit");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.TaskItemId)
            .IsRequired();

        builder.Property(a => a.NewStatus)
            .IsRequired();

        builder.Property(a => a.ChangedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(a => a.ChangedBy)
            .HasMaxLength(100);
            
        // We do not configure a foreign key explicitly because the audit is populated via a trigger,
        // but let's configure the relationship so EF knows about it if needed, or simply let it be a loose reference.
        // Loose reference is fine since it's just an audit table.
    }
}
