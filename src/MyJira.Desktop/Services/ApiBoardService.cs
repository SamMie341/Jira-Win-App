using System.Net.Http;
using System.Net.Http.Json;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;
using MyJira.Domain.Enums;

namespace MyJira.Desktop.Services;

public class ApiBoardService(HttpClient http) : IBoardService
{
    private record CreateIssuePayload(
        int ProjectId,
        string ProjectKey,
        string Title,
        string Description,
        IssuePriority Priority,
        DateTime? DueDate,
        int? AssigneeId);

    private record UpdateIssuePayload(
        string Title,
        string Description,
        IssueStatus Status,
        IssuePriority Priority,
        DateTime? DueDate,
        int? AssigneeId);

    private record MoveStatusPayload(IssueStatus Status);
    private record AddCommentPayload(string Content);

    public async Task<List<IssueItem>> GetIssuesAsync()
        => await http.GetFromJsonAsync<List<IssueItem>>("api/issues") ?? [];

    public async Task<List<IssueItem>> GetIssuesByProjectAsync(int projectId)
        => await http.GetFromJsonAsync<List<IssueItem>>($"api/projects/{projectId}/issues") ?? [];

    public Task<IssueItem?> GetIssueByIdAsync(int id)
        => http.GetFromJsonAsync<IssueItem>($"api/issues/{id}");

    public async Task<IssueItem> CreateIssueAsync(
        int projectId,
        string projectKey,
        string title,
        string description = "",
        IssuePriority priority = IssuePriority.Medium,
        DateTime? dueDate = null,
        int? assigneeId = null)
    {
        var payload = new CreateIssuePayload(projectId, projectKey, title, description, priority, dueDate, assigneeId);
        var response = await http.PostAsJsonAsync("api/issues", payload);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueItem>()
            ?? throw new InvalidOperationException("Failed to deserialize created issue.");
    }

    public async Task MoveStatusAsync(IssueItem issue, IssueStatus newStatus)
    {
        var response = await http.PatchAsJsonAsync($"api/issues/{issue.Id}/status", new MoveStatusPayload(newStatus));
        response.EnsureSuccessStatusCode();
        issue.Status = newStatus;
    }

    public async Task UpdateIssueAsync(IssueItem issue)
    {
        var payload = new UpdateIssuePayload(
            issue.Title,
            issue.Description,
            issue.Status,
            issue.Priority,
            issue.DueDate,
            issue.AssigneeId);
        var response = await http.PutAsJsonAsync($"api/issues/{issue.Id}", payload);
        response.EnsureSuccessStatusCode();

        var updated = await response.Content.ReadFromJsonAsync<IssueItem>();
        if (updated is not null)
        {
            issue.DueDate = updated.DueDate;
            issue.Assignee = updated.Assignee;
        }
    }

    public async Task DeleteIssueAsync(IssueItem issue)
    {
        var response = await http.DeleteAsync($"api/issues/{issue.Id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<IssueComment>> GetCommentsAsync(int issueItemId)
        => await http.GetFromJsonAsync<List<IssueComment>>($"api/issues/{issueItemId}/comments") ?? [];

    public Task<IssueComment?> GetCommentByIdAsync(int commentId)
        => Task.FromResult<IssueComment?>(null);

    public async Task<IssueComment> AddCommentAsync(int issueItemId, string content, int? authorId = null, string authorName = "")
    {
        var response = await http.PostAsJsonAsync($"api/issues/{issueItemId}/comments", new AddCommentPayload(content));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueComment>()
            ?? throw new InvalidOperationException("Failed to deserialize created comment.");
    }

    public async Task DeleteCommentAsync(IssueComment comment)
    {
        var response = await http.DeleteAsync($"api/issues/{comment.IssueItemId}/comments/{comment.Id}");
        response.EnsureSuccessStatusCode();
    }
}
