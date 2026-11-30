using System;
using System.Collections.Generic;
using System.Text;

namespace MyJira.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<IssueItem> Issues { get; set; } = [];
}
