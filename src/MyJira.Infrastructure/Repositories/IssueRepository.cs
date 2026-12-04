using Microsoft.EntityFrameworkCore;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;
using MyJira.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyJira.Infrastructure.Repositories;

public class IssueRepository(AppDbContext db) : IIssueRepository
{
    public Task<List<IssueItem>> GetAllAsync()
        => db.Issues.Include(x => x.Assignee).OrderByDescending(x => x.Id).ToListAsync();

    public Task<List<IssueItem>> GetByProjectIdAsync(int projectId)
        => db.Issues.Include(x => x.Assignee).Where(x => x.ProjectId == projectId).OrderByDescending(x => x.Id).ToListAsync();

    public Task<IssueItem?> GetByIdAsync(int id)
        => db.Issues.Include(x => x.Assignee).FirstOrDefaultAsync(x => x.Id == id);

    public async Task AddAsync(IssueItem issue)
    {
        issue.Assignee = null;
        db.Issues.Add(issue);
        await db.SaveChangesAsync();

        if (issue.AssigneeId.HasValue)
            await db.Entry(issue).Reference(x => x.Assignee).LoadAsync();
    }

    public async Task UpdateAsync(IssueItem issue)
    {
        db.Issues.Update(issue);
        await db.SaveChangesAsync();

        if (issue.AssigneeId.HasValue)
            await db.Entry(issue).Reference(x => x.Assignee).LoadAsync();
        else
            issue.Assignee = null;
    }

    public async Task DeleteAsync(IssueItem issue)
    {
        db.Issues.Remove(issue);
        await db.SaveChangesAsync();
    }

    public Task<List<IssueComment>> GetCommentsAsync(int issueItemId) => db.Comments.Where(x => x.IssueItemId == issueItemId).OrderByDescending(x => x.Id).ToListAsync();
    public Task<IssueComment?> GetCommentByIdAsync(int commentId) => db.Comments.FirstOrDefaultAsync(x => x.Id == commentId);
    public async Task AddCommentAsync(IssueComment comment)
    {
        db.Comments.Add(comment);
        await db.SaveChangesAsync();
    }

    public async Task DeleteCommentAsync(IssueComment comment)
    {
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
    }
}
