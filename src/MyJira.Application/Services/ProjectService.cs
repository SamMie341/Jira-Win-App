using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;

namespace MyJira.Application.Services;

public class ProjectService(IProjectRpeository projectRpeository) : IProjectService
{
    public Task<List<Project>> GetProjectsAsync() => projectRpeository.GetAllAsync();

    public async Task<Project> CreateProjectAsync(string name, string key)
    {
        var project = new Project
        {
            Name = name.Trim(),
            Key = key.Trim().ToUpperInvariant()
        };
        await projectRpeository.AddAsync(project);
        return project;
    }
    public Task DeleteProjectAsync(Project project) => projectRpeository.DeleteAsync(project);

    public async Task RenameProjectAsync(Project project, string newName)
    {
        project.Name = newName.Trim();
        await projectRpeository.UpdateAsync(project);
    }
}
