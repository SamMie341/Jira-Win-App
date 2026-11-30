using MyJira.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyJira.Domain.Entities;

public class IssueItem
{
    public int Id { get; set; }
    public string IssueKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueStatus Status { get; set; } = IssueStatus.ToDo;
    public IssuePriority Priority { get; set; } = IssuePriority.Medium;
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    public int? AssigneeId { get; set; }
    public AppUser? Assignee { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<IssueComment> Comments { get; set; } = [];
    public DateTime? DueDate { get; set; }
    public bool IsOverdue => DueDate.HasValue && Status != IssueStatus.Done && DueDate.Value.Date < DateTime.Today;
    public bool IsDueSoon => DueDate.HasValue && Status != IssueStatus.Done && !IsOverdue && DueDate.Value.Date <= DateTime.Today.AddDays(2);
}