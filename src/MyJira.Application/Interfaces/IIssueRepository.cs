using MyJira.Domain.Entities;

namespace MyJira.Application.Interfaces;

public interface IIssueRepository
{
    Task<List<IssueItem>> GetAllAsync();
    Task<List<IssueItem>> GetByProjectIdAsync(int projectId);
    Task<IssueItem?> GetByIdAsync(int id);
    Task AddAsync(IssueItem issue);
    Task UpdateAsync(IssueItem issue);
    Task DeleteAsync(IssueItem issue);
    Task<List<IssueComment>> GetCommentsAsync(int issueItemId);
    Task<IssueComment?> GetCommentByIdAsync(int commentId);
    Task AddCommentAsync(IssueComment comment);
    Task DeleteCommentAsync(IssueComment comment);
}
