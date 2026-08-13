using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentusTechExam.Domain.Entities;

namespace VentusTechExam.Infrastructure.Persistence.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems", tb => tb.HasTrigger("trg_AuditTaskStatusChange"));

        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(500);

        builder.Property(t => t.Priority)
            .IsRequired();

        builder.Property(t => t.Estatus)
            .IsRequired();

        builder.Property(t => t.UsuarioResponsable)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.FechaCreacion)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(t => t.Estatus);
        builder.HasIndex(t => t.Priority);
        builder.HasIndex(t => t.UsuarioResponsable);
        builder.HasIndex(t => t.FechaLimite);
        
        // Unique constraint: No duplicate titles per user
        builder.HasIndex(t => new { t.UsuarioResponsable, t.Title })
            .IsUnique();
    }
}
