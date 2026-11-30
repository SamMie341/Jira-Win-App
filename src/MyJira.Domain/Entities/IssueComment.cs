using System;
using System.Collections.Generic;
using System.Text;

namespace MyJira.Domain.Entities;

public class IssueComment
{
    public int Id { get; set; }
    public int IssueItemId { get; set; }
    public IssueItem? IssueItem { get; set; }
    public int? AuthorId { get; set; }
    public AppUser? Author { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
