using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;
using MyJira.Domain.Enums;

namespace MyJira.Application.Services;

public class BoardService(IIssueRepository issueRepository) : IBoardService
{
    public Task<List<IssueItem>> GetIssuesAsync() => issueRepository.GetAllAsync();
    public Task<List<IssueItem>> GetIssuesByProjectAsync(int projectId) => issueRepository.GetByProjectIdAsync(projectId);
    public Task<IssueItem?> GetIssueByIdAsync(int id) => issueRepository.GetByIdAsync(id);

    public async Task<IssueItem> CreateIssueAsync(
        int projectId,
        string projectKey,
        string title,
        string description = "",
        IssuePriority priority = IssuePriority.Medium,
        DateTime? dueDate = null,
        int? assigneeId = null
        )
    {
        var existing = await issueRepository.GetByProjectIdAsync(projectId);
        var maxNumber = existing
            .Select(x => int.TryParse(x.IssueKey.Split('-').LastOrDefault(), out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();

        var issue = new IssueItem
        {
            ProjectId = projectId,
            IssueKey = $"{projectKey}-{maxNumber + 1}",
            Title = title,
            Description = description,
            Status = IssueStatus.ToDo,
            Priority = priority,
            DueDate = NormalizeUtcDate(dueDate),
            AssigneeId = assigneeId,
        };

        await issueRepository.AddAsync(issue);
        return issue;
    }

    public async Task MoveStatusAsync(IssueItem issue, IssueStatus newStatus)
    {
        issue.Status = newStatus;
        await issueRepository.UpdateAsync(issue);
    }

    public Task UpdateIssueAsync(IssueItem issue)
        {
        issue.DueDate = NormalizeUtcDate(issue.DueDate);
       return issueRepository.UpdateAsync(issue); 
    }
    private static DateTime? NormalizeUtcDate(DateTime? date) => date.HasValue ? DateTime.SpecifyKind(date.Value.Date, DateTimeKind.Utc) : null;

    public Task DeleteIssueAsync(IssueItem issue)
        => issueRepository.DeleteAsync(issue);

    public Task<List<IssueComment>> GetCommentsAsync(int issueItemId) => issueRepository.GetCommentsAsync(issueItemId);
    public Task<IssueComment?> GetCommentByIdAsync(int commentId) => issueRepository.GetCommentByIdAsync(commentId);

    public async Task<IssueComment> AddCommentAsync(int issueItemId, string content, int? authorId = null, string authorName = "")
    {
        var comment = new IssueComment
        {
            IssueItemId = issueItemId,
            AuthorId = authorId,
            AuthorName = string.IsNullOrWhiteSpace(authorName) ? "User" : authorName.Trim(),
            Content = content.Trim()
        };

        await issueRepository.AddCommentAsync(comment);
        return comment;
    }

    public Task DeleteCommentAsync(IssueComment comment)
        => issueRepository.DeleteCommentAsync(comment);
}