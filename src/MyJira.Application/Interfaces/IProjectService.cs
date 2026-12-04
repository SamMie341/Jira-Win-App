using MyJira.Domain.Entities;

namespace MyJira.Application.Interfaces;

public interface IProjectService
{
    Task<List<Project>> GetProjectsAsync();
    Task<Project> CreateProjectAsync(string name, string key);
    Task DeleteProjectAsync(Project project);
    Task RenameProjectAsync(Project project, string newName);
}
