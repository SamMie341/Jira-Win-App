using Microsoft.Extensions.DependencyInjection;
using MyJira.Application.Interfaces;
using MyJira.Application.Services;

namespace MyJira.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBoardService, BoardService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<BoardService>();
        services.AddScoped<ProjectService>();
        return services;
    }
}
