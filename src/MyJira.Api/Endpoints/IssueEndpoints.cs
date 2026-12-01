using Microsoft.AspNetCore.SignalR;
using MyJira.Api.Hubs;
using MyJira.Application.Interfaces;
using MyJira.Domain.Enums;
using System.Security.Claims;

namespace MyJira.Api.Endpoints;

public static class IssueEndpoints
{
    public record CreateIssueRequest(
        int ProjectId,
        string ProjectKey,
        string Title,
        string Description = "",
        IssuePriority Priority = IssuePriority.Medium,
        DateTime? DueDate = null,
        int? AssigneeId = null);

    public record UpdateIssueRequest(
        string Title,
        string Description,
        IssueStatus Status,
        IssuePriority Priority,
        DateTime? DueDate,
        int? AssigneeId = null);

    public record MoveStatusRequest(IssueStatus Status);
    public record AddCommentRequest(string Content);

    public static IEndpointRouteBuilder MapIssueEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/projects/{projectId:int}/issues", async (int projectId, IBoardService boardService) =>
        {
            var issues = await boardService.GetIssuesByProjectAsync(projectId);
            return Results.Ok(issues);
        })
        .RequireAuthorization()
        .WithTags("Issues");

        var group = app.MapGroup("/api/issues")
            .RequireAuthorization()
            .WithTags("Issues");

        group.MapGet("/", async (IBoardService boardService) =>
            Results.Ok(await boardService.GetIssuesAsync()));

        group.MapPost("/", async (CreateIssueRequest request, IBoardService boardService, IHubContext < BoardHub > hub) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.ProjectKey))
                return Results.BadRequest("Title and ProjectKey are required.");

            var created = await boardService.CreateIssueAsync(
                request.ProjectId,
                request.ProjectKey,
                request.Title,
                request.Description,
                request.Priority,
                request.DueDate,
                request.AssigneeId);
            await hub.Clients.All.SendAsync("BoardChanged", created.ProjectId);

            return Results.Created($"/api/issues/{created.Id}", created);
        });

        group.MapPut("/{id:int}", async (int id, UpdateIssueRequest request, IBoardService boardService, IHubContext < BoardHub > hub) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest("Title is required.");

            var issue = await boardService.GetIssueByIdAsync(id);
            if (issue is null) return Results.NotFound();

            issue.Title = request.Title.Trim();
            issue.Description = request.Description;
            issue.Status = request.Status;
            issue.Priority = request.Priority;
            issue.DueDate = request.DueDate;
            issue.Assignee = null;
            issue.AssigneeId = request.AssigneeId;

            await boardService.UpdateIssueAsync(issue);
            await hub.Clients.All.SendAsync("BoardChanged", issue.ProjectId);
            return Results.Ok(issue);
        });

        group.MapPatch("/{id:int}/status", async (int id, MoveStatusRequest request, IBoardService boardService, IHubContext < BoardHub > hub) =>
        {
            var issue = await boardService.GetIssueByIdAsync(id);
            if (issue is null) return Results.NotFound();

            await boardService.MoveStatusAsync(issue, request.Status);
            await hub.Clients.All.SendAsync("BoardChanged", issue.ProjectId);
            return Results.Ok(issue);
        });

        group.MapDelete("/{id:int}", async (int id, IBoardService boardService, IHubContext < BoardHub > hub) =>
        {
            var issue = await boardService.GetIssueByIdAsync(id);
            if (issue is null) return Results.NotFound();

            await boardService.DeleteIssueAsync(issue);
            await hub.Clients.All.SendAsync("BoardChanged", issue.ProjectId);
            return Results.NoContent();
        });

        group.MapGet("/{issueId:int}/comments", async (int issueId, IBoardService boardService) =>
            Results.Ok(await boardService.GetCommentsAsync(issueId)));

        group.MapPost("/{issueId:int}/comments", async (int issueId, AddCommentRequest request, ClaimsPrincipal user, IBoardService boardService, IHubContext < BoardHub > hub) =>
        {
            if (string.IsNullOrWhiteSpace(request.Content))
                return Results.BadRequest("Comment content is required.");

            var issue = await boardService.GetIssueByIdAsync(issueId);
            if (issue is null) return Results.NotFound();

            int? authorId = int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : null;
            var authorName = user.FindFirstValue("display_name") ?? user.FindFirstValue(ClaimTypes.Name) ?? "User";

            var comment = await boardService.AddCommentAsync(issueId, request.Content, authorId, authorName);

            await hub.Clients.All.SendAsync("CommentChanged", issueId);

            return Results.Created($"/api/issues/{issueId}/comments/{comment.Id}", comment);
        });

        return app;
    }
}
