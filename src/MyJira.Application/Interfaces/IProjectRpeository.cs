using MyJira.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyJira.Application.Interfaces;

public interface IProjectRpeository
{
    Task<List<Project>> GetAllAsync();
    Task AddAsync(Project project);
    Task DeleteAsync(Project project);
}
