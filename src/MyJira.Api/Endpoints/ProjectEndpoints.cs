using Microsoft.AspNetCore.SignalR;
using MyJira.Api.Hubs;
using MyJira.Application.Interfaces;

namespace MyJira.Api.Endpoints;

public static class ProjectEndpoints
{
    public record CreateProjectRequest(string Name, string Key);
    public record RenameProjectRequest(string Name);

    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/projects")
            .RequireAuthorization()
            .WithTags("Projects");

        group.MapGet("/", async (IProjectService projectService) =>
        {
            var projects = await projectService.GetProjectsAsync();
            return Results.Ok(projects);
        });

        group.MapPost("/", async (CreateProjectRequest request, IProjectService projectService, IHubContext<BoardHub> hub) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Key))
                return Results.BadRequest("Project name and key are required.");

            var created = await projectService.CreateProjectAsync(request.Name, request.Key);
            await hub.Clients.All.SendAsync("ProjectsChanged");
            return Results.Created($"/api/projects/{created.Id}", created);
        });

        group.MapPut("/{id:int}", async (int id, RenameProjectRequest request, IProjectService projectService, IHubContext<BoardHub> hub) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest("Project name is required.");

            var projects = await projectService.GetProjectsAsync();
            var project = projects.FirstOrDefault(p => p.Id == id);
            if (project is null)
                return Results.NotFound();

            await projectService.RenameProjectAsync(project, request.Name);
            await hub.Clients.All.SendAsync("ProjectsChanged");
            return Results.Ok(project);
        });

        group.MapDelete("/{id:int}", async (int id, IProjectService projectService, IHubContext<BoardHub> hub) =>
        {
            var projects = await projectService.GetProjectsAsync();
            var project = projects.FirstOrDefault(p => p.Id == id);
            if (project is null)
                return Results.NotFound();

            if (projects.Count <= 1)
                return Results.BadRequest("At least one project must remain.");

            await projectService.DeleteProjectAsync(project);
            await hub.Clients.All.SendAsync("ProjectsChanged");
            return Results.NoContent();
        });

        return app;
    }
}
