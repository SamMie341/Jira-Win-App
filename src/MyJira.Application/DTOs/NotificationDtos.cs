namespace MyJira.Application.DTOs;

public record IssueAssignedNotice(int IssueId, string IssueKey, string Title, int AssigneeId, string ActorName);

public record IssueCommentedNotice(int IssueId, string IssueKey, string Title, int AssigneeId, string AuthorName, string Content);
