using System.Net.Http;
using Microsoft.AspNetCore.SignalR.Client;
using MyJira.Application.DTOs;

namespace MyJira.Desktop.Services;

public class BoardRealtimeService(HttpClient http, SessionService session)
{
    private HubConnection? _connection;

    public event Action<int?>? BoardChanged;
    public event Action<int>? CommentsChanged;
    public event Action? ProjectsChanged;
    public event Action<IssueAssignedNotice>? IssueAssigned;
    public event Action<IssueCommentedNotice>? IssueCommented;

    public async Task StartAsync()
    {
        if (_connection is not null) return;

        var hubUrl = new Uri(http.BaseAddress!, "/hubs/board");

        _connection = new HubConnectionBuilder().WithUrl(hubUrl, options =>
        {
            options.AccessTokenProvider = () => Task.FromResult(session.Token);
        }).WithAutomaticReconnect().Build();

        _connection.On<int?>("BoardChanged", projectId => BoardChanged?.Invoke(projectId));
        _connection.On<int>("CommentChanged", issueId => CommentsChanged?.Invoke(issueId));
        _connection.On("ProjectsChanged", () => ProjectsChanged?.Invoke());
        _connection.On<IssueAssignedNotice>("IssueAssigned", notice => IssueAssigned?.Invoke(notice));
        _connection.On<IssueCommentedNotice>("IssueCommented", notice => IssueCommented?.Invoke(notice));

        await _connection.StartAsync();
    }

    public async Task StopAsync()
    {
        if (_connection is null) return;

        await _connection.StopAsync();
        await _connection.DisposeAsync();
        _connection = null;
    }
}
