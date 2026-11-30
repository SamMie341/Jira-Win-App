using System.Net.Http;
using System.Net.Http.Json;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;

namespace MyJira.Desktop.Services;

public class ApiProjectService(HttpClient http) : IProjectService
{
    private record CreateProjectPayload(string Name, string Key);

    public async Task<List<Project>> GetProjectsAsync()
        => await http.GetFromJsonAsync<List<Project>>("api/projects") ?? [];

    public async Task<Project> CreateProjectAsync(string name, string key)
    {
        var response = await http.PostAsJsonAsync("api/projects", new CreateProjectPayload(name, key));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Project>()
            ?? throw new InvalidOperationException("Failed to deserialize created project.");
    }

    public async Task DeleteProjectAsync(Project project)
    {
        var response = await http.DeleteAsync($"api/projects/{project.Id}");
        response.EnsureSuccessStatusCode();
    }
}
