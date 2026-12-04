using MyJira.Domain.Entities;
using MyJira.Domain.Enums;

namespace MyJira.Application.Interfaces;

public interface IBoardService
{
    Task<List<IssueItem>> GetIssuesAsync();
    Task<List<IssueItem>> GetIssuesByProjectAsync(int projectId);
    Task<IssueItem?> GetIssueByIdAsync(int id);
    Task<IssueItem> CreateIssueAsync(
        int projectId,
        string projectKey,
        string title,
        string description = "",
        IssuePriority priority = IssuePriority.Medium,
        DateTime? dueDate = null,
        int? assigneeId = null);
    Task MoveStatusAsync(IssueItem issue, IssueStatus newStatus);
    Task UpdateIssueAsync(IssueItem issue);
    Task DeleteIssueAsync(IssueItem issue);
    Task<List<IssueComment>> GetCommentsAsync(int issueItemId);
    Task<IssueComment?> GetCommentByIdAsync(int commentId);
    Task<IssueComment> AddCommentAsync(int issueItemId, string content, int? authorId = null, string authorName = "");
    Task DeleteCommentAsync(IssueComment comment);
}
