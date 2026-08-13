using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VentusTechExam.Application.Common.Interfaces;
using VentusTechExam.Domain.Interfaces;
using VentusTechExam.Infrastructure.Persistence;
using VentusTechExam.Infrastructure.Persistence.Repositories;
using VentusTechExam.Infrastructure.Services;

namespace VentusTechExam.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
