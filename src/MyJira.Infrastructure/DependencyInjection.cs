using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;
using MyJira.Infrastructure.Persistence;
using MyJira.Infrastructure.Repositories;

namespace MyJira.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IProjectRpeository, ProjectRepository>();
        services.AddScoped<IIssueRepository, IssueRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }

    public static void InitializeDatabase(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        if(!db.Projects.Any())
        {
            var defaultProject = new Project { Name="Defaullt Project", Key = "APP" };
            db.Projects.Add(defaultProject);
            db.SaveChanges();

            var orphanIssues = db.Issues.Where(x => x.ProjectId == null).ToList();
            foreach (var issue in orphanIssues) issue.ProjectId = defaultProject.Id;

            if (orphanIssues.Count > 0) db.SaveChanges();
        }
    }
}
