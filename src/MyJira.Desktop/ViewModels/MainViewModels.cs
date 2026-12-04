using System.Collections.ObjectModel;
using System.Net;
using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyJira.Application.DTOs;
using MyJira.Application.Interfaces;
using MyJira.Desktop.Services;
using MyJira.Domain.Entities;
using MyJira.Domain.Enums;

namespace MyJira.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private static readonly UserSummary UnassignedOption = new(0, "", "Unassigned");

    private readonly IBoardService _boardService;
    private readonly List<IssueItem> _allIssues = [];
    private readonly IProjectService _projectService;
    private readonly IAuthService _authService;
    private readonly SessionService _sessionService;
    private readonly IDialogService _dialogService;
    private readonly BoardRealtimeService _realtimeService;

    [ObservableProperty]
    private string _newIssueTitle = string.Empty;

    [ObservableProperty]
    private IssuePriority _newIssuePriority = IssuePriority.Medium;

    [ObservableProperty]
    private DateTime? _newIssueDueDate;

    [ObservableProperty]
    private UserSummary? _newIssueAssignee = UnassignedOption;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedPriorityFilter = "All";

    [ObservableProperty]
    private bool _onlyMyIssues;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDetailOpen))]
    private IssueItem? _selectedIssue;

    [ObservableProperty]
    private Project? _selectedProject;

    [ObservableProperty]
    private string _newProjectName = string.Empty;

    [ObservableProperty]
    private string _newProjectKey = string.Empty;

    [ObservableProperty]
    private string _editTitle = string.Empty;

    [ObservableProperty]
    private string _editDescription = string.Empty;

    [ObservableProperty]
    private IssueStatus _editStatus;

    [ObservableProperty]
    private IssuePriority _editPriority;

    [ObservableProperty]
    private DateTime? _editDueDate;

    [ObservableProperty]
    private UserSummary? _editAssignee = UnassignedOption;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDueAlert))]
    private string _dueAlertText = string.Empty;

    [ObservableProperty]
    private string _newCommentText = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _loadingMessage = "ກຳລັງໂຫຼດ...";

    private bool _isInitializing;

    public bool IsDetailOpen => SelectedIssue is not null;
    public bool HasDueAlert => !string.IsNullOrEmpty(DueAlertText);
    public string CurrentUserDisplayName => _sessionService.CurrentUser?.DisplayName ?? "Guest";
    public int? CurrentUserId => _sessionService.CurrentUser?.Id;

    public IReadOnlyList<IssueStatus> StatusOptions { get; } = Enum.GetValues<IssueStatus>();
    public IReadOnlyList<IssuePriority> PriorityOptions { get; } = Enum.GetValues<IssuePriority>();
    public IReadOnlyList<string> PriorityFilterOptions { get; } = ["All", .. Enum.GetNames<IssuePriority>()];

    public ObservableCollection<UserSummary> UserOptions { get; } = [UnassignedOption];
    public ObservableCollection<IssueItem> ToDoIssues { get; } = [];
    public ObservableCollection<IssueItem> InProgressIssues { get; } = [];
    public ObservableCollection<IssueItem> DoneIssues { get; } = [];
    public ObservableCollection<Project> Projects { get; } = [];
    public ObservableCollection<IssueComment> Comments { get; set; } = [];

    public MainViewModel(
        IBoardService boardService,
        IProjectService projectService,
        IAuthService authService,
        SessionService sessionService,
        IDialogService dialogService,
        BoardRealtimeService realtimeService)
    {
        _boardService = boardService;
        _projectService = projectService;
        _authService = authService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _realtimeService = realtimeService;

        _realtimeService.BoardChanged += OnBoardChanged;
        _realtimeService.CommentsChanged += OnCommentsChanged;
        _realtimeService.ProjectsChanged += OnProjectsChanged;
        _realtimeService.IssueAssigned += OnIssueAssigned;
        _realtimeService.IssueCommented += OnIssueCommented;
    }

    public void DetachRealtime()
    {
        _realtimeService.BoardChanged -= OnBoardChanged;
        _realtimeService.CommentsChanged -= OnCommentsChanged;
        _realtimeService.ProjectsChanged -= OnProjectsChanged;
        _realtimeService.IssueAssigned -= OnIssueAssigned;
        _realtimeService.IssueCommented -= OnIssueCommented;
    }

    private void OnBoardChanged(int? projectId)
    {
        System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
        {
            if (IsBusy) return;
            if (SelectedProject is not null && (projectId is null || projectId == SelectedProject.Id))
                await LoadIssuesCoreAsync();
        });
    }

    private void OnCommentsChanged(int issueId)
    {
        System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
        {
            if (IsBusy) return;
            if (SelectedIssue?.Id == issueId)
                await LoadCommentsAsync(issueId);
        });
    }

    private void OnProjectsChanged()
    {
        System.Windows.Application.Current.Dispatcher.InvokeAsync(async () =>
        {
            if (IsBusy) return;
            var currentId = SelectedProject?.Id;
            var projects = await _projectService.GetProjectsAsync();
            _isInitializing = true;
            try
            {
                Projects.Clear();
                foreach (var p in projects) Projects.Add(p);
                SelectedProject = Projects.FirstOrDefault(p => p.Id == currentId) ?? Projects.FirstOrDefault();
            }
            finally
            {
                _isInitializing = false;
            }
            await LoadIssuesCoreAsync();
        });
    }

    private void OnIssueAssigned(IssueAssignedNotice notice)
    {
        if (notice.AssigneeId != _sessionService.CurrentUser?.Id) return;
        System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            ToastService.Show($"มอบหมายงาน {notice.IssueKey}", $"{notice.ActorName} มอบหมาย \"{notice.Title}\" ให้คุณ");
        });
    }

    private void OnIssueCommented(IssueCommentedNotice notice)
    {
        if (notice.AssigneeId != _sessionService.CurrentUser?.Id) return;
        System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            ToastService.Show($"Comment ใหม่ใน {notice.IssueKey}", $"{notice.AuthorName}: {notice.Content}");
        });
    }

    partial void OnSearchTextChanged(string value) => RefreshColumns();
    partial void OnSelectedPriorityFilterChanged(string value) => RefreshColumns();
    partial void OnOnlyMyIssuesChanged(bool value) => RefreshColumns();

    partial void OnSelectedProjectChanged(Project? value)
    {
        SelectedIssue = null;
        if (_isInitializing) return;
        _ = RunBusyAsync("ກຳລັງໂຫຼດຂໍ້ມູນ...", LoadIssuesCoreAsync);
    }

    private ObservableCollection<IssueItem> GetCollection(IssueStatus status) => status switch
    {
        IssueStatus.ToDo => ToDoIssues,
        IssueStatus.InProgress => InProgressIssues,
        IssueStatus.Done => DoneIssues,
        _ => ToDoIssues
    };

    private void RefreshColumns()
    {
        ToDoIssues.Clear();
        InProgressIssues.Clear();
        DoneIssues.Clear();

        var keyword = SearchText.Trim();
        IEnumerable<IssueItem> filtered = _allIssues;

        if (!string.IsNullOrEmpty(keyword))
        {
            filtered = filtered.Where(x =>
                x.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                x.IssueKey.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (OnlyMyIssues && _sessionService.CurrentUser is { } currentUser)
        {
            filtered = filtered.Where(x => x.AssigneeId == currentUser.Id);
        }

        if (SelectedPriorityFilter != "All" &&
            Enum.TryParse<IssuePriority>(SelectedPriorityFilter, out var filterPriority))
        {
            filtered = filtered.Where(x => x.Priority == filterPriority);
        }

        foreach (var item in filtered)
        {
            GetCollection(item.Status).Add(item);
        }

        var overdueCount = _allIssues.Count(x => x.IsOverdue);
        var dueSoonCount = _allIssues.Count(x => x.IsDueSoon);
        var alerts = new List<string>();
        if (overdueCount > 0) alerts.Add($"⚠️ เลยกำหนด {overdueCount} งาน");
        if (dueSoonCount > 0) alerts.Add($"⏰ ใกล้ครบกำหนด (ภายใน 2 วัน) {dueSoonCount} งาน");
        DueAlertText = string.Join("   |   ", alerts);
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await RunBusyAsync("ກຳລັງເຊື່ອມຕໍ່ເຊີບເວີ...", async () =>
        {
            _isInitializing = true;
            try
            {
                UserOptions.Clear();
                UserOptions.Add(UnassignedOption);
                var users = await _authService.GetUsersAsync();
                foreach (var u in users)
                    UserOptions.Add(u);
                NewIssueAssignee = UnassignedOption;

                Projects.Clear();
                var projects = await _projectService.GetProjectsAsync();
                foreach (var p in projects)
                    Projects.Add(p);

                SelectedProject = Projects.FirstOrDefault();
                await LoadIssuesCoreAsync();
            }
            finally
            {
                _isInitializing = false;
            }
        });

        try
        {
            await _realtimeService.StartAsync();
        }
        catch
        {
            // ไม่ให้การต่อ SignalR มาบล็อกการใช้งานบอร์ดหลัก
        }
    }

    private async Task LoadIssuesCoreAsync()
    {
        _allIssues.Clear();
        if (SelectedProject is null)
        {
            RefreshColumns();
            return;
        }

        var items = await _boardService.GetIssuesByProjectAsync(SelectedProject.Id);
        _allIssues.AddRange(items);
        RefreshColumns();
    }

    [RelayCommand]
    public async Task AddProjectAsync()
    {
        if (string.IsNullOrWhiteSpace(NewProjectName) || string.IsNullOrWhiteSpace(NewProjectKey)) return;
        await RunBusyAsync("ກຳລັງສ້າງ Project...", async () =>
        {
            var created = await _projectService.CreateProjectAsync(NewProjectName, NewProjectKey);
            Projects.Add(created);
            SelectedProject = created;
            await LoadIssuesCoreAsync();

            NewProjectName = string.Empty;
            NewProjectKey = string.Empty;
        });
    }

    [RelayCommand]
    public async Task RenameProjectAsync(Project? project)
    {
        if (project is null) return;

        var newName = _dialogService.Prompt("New project name:", "Rename Project", project.Name);
        if (string.IsNullOrWhiteSpace(newName) || newName.Trim() == project.Name)
            return;

        await RunBusyAsync("ກຳລັງປ່ຽນຊື່ Project...", async () =>
        {
            await _projectService.RenameProjectAsync(project, newName.Trim());
            var index = Projects.IndexOf(project);
            if (index >= 0)
            {
                Projects.RemoveAt(index);
                Projects.Insert(index, project);
                if (ReferenceEquals(SelectedProject, project) || SelectedProject is null)
                    SelectedProject = project;
            }
        });
    }

    [RelayCommand]
    public async Task AddIssueAsync()
    {
        if (SelectedProject is null || string.IsNullOrWhiteSpace(NewIssueTitle)) return;
        await RunBusyAsync("ກຳລັງສ້າງວຽກ...", async () =>
        {
            int? assigneeId = NewIssueAssignee is { Id: > 0 } u ? u.Id : null;

            var created = await _boardService.CreateIssueAsync(
                SelectedProject.Id,
                SelectedProject.Key,
                NewIssueTitle.Trim(),
                "",
                NewIssuePriority,
                NewIssueDueDate,
                assigneeId);

            _allIssues.Insert(0, created);
            RefreshColumns();

            NewIssueTitle = string.Empty;
            NewIssuePriority = IssuePriority.Medium;
            NewIssueDueDate = null;
            NewIssueAssignee = UnassignedOption;
        });
    }

    [RelayCommand]
    public async Task MoveRightAsync(IssueItem? issue)
    {
        if (issue is null) return;

        IssueStatus? nextStatus = issue.Status switch
        {
            IssueStatus.ToDo => IssueStatus.InProgress,
            IssueStatus.InProgress => IssueStatus.Done,
            _ => null
        };

        if (nextStatus is not null)
            await MoveToStatusAsync(issue, nextStatus.Value);
    }

    [RelayCommand]
    public async Task MoveLeftAsync(IssueItem? issue)
    {
        if (issue is null) return;

        IssueStatus? prevStatus = issue.Status switch
        {
            IssueStatus.Done => IssueStatus.InProgress,
            IssueStatus.InProgress => IssueStatus.ToDo,
            _ => null
        };

        if (prevStatus is not null)
            await MoveToStatusAsync(issue, prevStatus.Value);
    }

    public async Task MoveToStatusAsync(IssueItem issue, IssueStatus targetStatus)
    {
        if (issue.Status == targetStatus) return;
        await RunBusyAsync("ກຳລັງອັບເດດວຽກ...", async () =>
        {
            await _boardService.MoveStatusAsync(issue, targetStatus);
            _allIssues.Remove(issue);
            _allIssues.Insert(0, issue);
            RefreshColumns();

            if (ReferenceEquals(SelectedIssue, issue))
                EditStatus = targetStatus;
        });
    }

    [RelayCommand]
    public void SelectIssue(IssueItem? issue)
    {
        SelectedIssue = issue;
        if (issue is null)
        {
            Comments.Clear();
            return;
        }

        EditTitle = issue.Title;
        EditDescription = issue.Description;
        EditStatus = issue.Status;
        EditPriority = issue.Priority;
        EditDueDate = issue.DueDate;
        EditAssignee = UserOptions.FirstOrDefault(u => u.Id == (issue.AssigneeId ?? 0)) ?? UnassignedOption;
        _ = LoadCommentsAsync(issue.Id);
    }

    [RelayCommand]
    public void CloseDetail()
    {
        SelectedIssue = null;
        Comments.Clear();
    }

    [RelayCommand]
    public async Task SaveIssueAsync()
    {
        if (SelectedIssue is null || string.IsNullOrWhiteSpace(EditTitle)) return;
        await RunBusyAsync("ກຳລັງບັນທຶກ...", async () =>
        {
            SelectedIssue.Title = EditTitle.Trim();
            SelectedIssue.Description = EditDescription.Trim();
            SelectedIssue.Status = EditStatus;
            SelectedIssue.Priority = EditPriority;
            SelectedIssue.DueDate = EditDueDate;
            SelectedIssue.AssigneeId = EditAssignee is { Id: > 0 } u ? u.Id : null;

            await _boardService.UpdateIssueAsync(SelectedIssue);
            RefreshColumns();
        });
    }

    [RelayCommand]
    public async Task DeleteIssueAsync()
    {
        if (SelectedIssue is null) return;
        if (!_dialogService.Confirm($"ຕ້ອງການລົບວຽກ {SelectedIssue.IssueKey}: \"{SelectedIssue.Title}\" ຫຼືບໍ່?"))
            return;

        await RunBusyAsync("ກຳລັງລົບວຽກ...", async () =>
        {
            var toDelete = SelectedIssue;
            _allIssues.Remove(toDelete);
            await _boardService.DeleteIssueAsync(toDelete);
            SelectedIssue = null;
            RefreshColumns();
            Comments.Clear();
        });
    }

    [RelayCommand]
    public async Task DeleteProjectAsync(Project? project)
    {
        if (project is null) return;
        if (Projects.Count <= 1)
        {
            _dialogService.ShowInfo("ຕ້ອງມີຢ່າງນ້ອຍ 1 Project");
            return;
        }

        if (!_dialogService.Confirm($"ຕ້ອງການລົບ Project \"{project.Name} ({project.Key})\" ແລະ ວຽກທັງໝົດໃນ Project ນີ້ ຫຼື ບໍ່?"))
            return;

        await RunBusyAsync("ກຳລັງລົບ Project...", async () =>
        {
            await _projectService.DeleteProjectAsync(project);
            Projects.Remove(project);

            if (ReferenceEquals(SelectedProject, project))
                SelectedProject = Projects.FirstOrDefault();
            await LoadIssuesCoreAsync();
        });
    }

    private async Task LoadCommentsAsync(int issueItemId)
    {
        Comments.Clear();
        var items = await _boardService.GetCommentsAsync(issueItemId);
        foreach (var item in items)
            Comments.Add(item);
    }

    [RelayCommand]
    public async Task AddCommentAsync()
    {
        if (SelectedIssue is null || string.IsNullOrWhiteSpace(NewCommentText)) return;
        await RunBusyAsync("ກຳລັງສົ່ງ Comment...", async () =>
        {
            var created = await _boardService.AddCommentAsync(SelectedIssue.Id, NewCommentText);
            Comments.Insert(0, created);
            NewCommentText = string.Empty;
        });
    }

    [RelayCommand]
    public async Task DeleteCommentAsync(IssueComment? comment)
    {
        if (comment is null) return;
        if (!_dialogService.Confirm("ຕ້ອງການລົບ Comment ນີ້ຫຼືບໍ່?"))
            return;

        await RunBusyAsync("ກຳລັງລົບ Comment...", async () =>
        {
            await _boardService.DeleteCommentAsync(comment);
            Comments.Remove(comment);
        });
    }

    [RelayCommand]
    public Task RefreshAsync() => RunBusyAsync("ກຳລັງໂຫຼດ...", LoadIssuesCoreAsync);

    [RelayCommand]
    public void Logout()
    {
        (System.Windows.Application.Current as App)?.Logout();
    }

    private async Task RunBusyAsync(string message, Func<Task> action)
    {
        if (IsBusy) return;
        LoadingMessage = message;
        IsBusy = true;
        try
        {
            await action();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            _dialogService.ShowInfo("Session ໝົດອາຍຸ ກະລຸນາເຂົ້າສູ່ລະບົບໃໝ່");
            Logout();
        }
        catch (Exception ex)
        {
            _dialogService.ShowInfo($"ເກີດຂໍ້ຜິດພາດ: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
