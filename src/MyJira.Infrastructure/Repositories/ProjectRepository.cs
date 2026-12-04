using Microsoft.EntityFrameworkCore;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;
using MyJira.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyJira.Infrastructure.Repositories;

public class ProjectRepository(AppDbContext db) : IProjectRpeository
{
    public async Task AddAsync(Project project)
    {
        db.Projects.Add(project);
        await db.SaveChangesAsync();
    }

    public Task<List<Project>> GetAllAsync()
    =>
        db.Projects.OrderBy(x => x.Id).ToListAsync();

    public async Task DeleteAsync(Project project)
    {
        var issues = await db.Issues.Where(x => x.ProjectId == project.Id).ToListAsync();
        db.Issues.RemoveRange(issues);
        db.Projects.Remove(project);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Project project)
    {
        db.Projects.Update(project);
        await db.SaveChangesAsync();
    }
}
