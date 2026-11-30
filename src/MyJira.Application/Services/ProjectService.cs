using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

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
}
