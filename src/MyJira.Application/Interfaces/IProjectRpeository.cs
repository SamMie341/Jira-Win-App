using MyJira.Domain.Entities;

namespace MyJira.Application.Interfaces;

public interface IProjectRpeository
{
    Task<List<Project>> GetAllAsync();
    Task AddAsync(Project project);
    Task DeleteAsync(Project project);
    Task UpdateAsync(Project project);
}
