using System.Net.Http;
using System.Net.Http.Json;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;

namespace MyJira.Desktop.Services;

public class ApiProjectService(HttpClient http) : IProjectService
{
    private record CreateProjectPayload(string Name, string Key);
    private record RenameProjectPayload(string Name);

    public async Task<List<Project>> GetProjectsAsync()
        => await http.GetFromJsonAsync<List<Project>>("api/projects") ?? [];

    public async Task<Project> CreateProjectAsync(string name, string key)
    {
        var response = await http.PostAsJsonAsync("api/projects", new CreateProjectPayload(name, key));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Project>()
            ?? throw new InvalidOperationException("Failed to deserialize created project.");
    }

    public async Task RenameProjectAsync(Project project, string newName)
    {
        var response = await http.PutAsJsonAsync($"api/projects/{project.Id}", new RenameProjectPayload(newName));
        response.EnsureSuccessStatusCode();
        project.Name = newName.Trim();
    }

    public async Task DeleteProjectAsync(Project project)
    {
        var response = await http.DeleteAsync($"api/projects/{project.Id}");
        response.EnsureSuccessStatusCode();
    }
}
