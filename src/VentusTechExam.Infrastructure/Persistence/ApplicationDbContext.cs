using System.Reflection;
using Microsoft.EntityFrameworkCore;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Infrastructure.Persistence.Models;

namespace VentusTechExam.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<TaskStatusAudit> TaskStatusAudit => Set<TaskStatusAudit>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(builder);
    }
}
