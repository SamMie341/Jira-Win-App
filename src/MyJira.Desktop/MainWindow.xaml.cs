using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MyJira.Desktop.ViewModels;
using MyJira.Domain.Entities;
using MyJira.Domain.Enums;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace MyJira.Desktop;

public partial class MainWindow : FluentWindow
{
    private static readonly Brush DropHighlightBrush = new SolidColorBrush(Color.FromRgb(0, 82, 204));
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadAsync();
    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel.DetachRealtime();
        base.OnClosed(e);
    }

    private void Column_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(typeof(IssueItem)))
        {
            e.Effects = DragDropEffects.Move;
            if (sender is Border border)
                border.BorderBrush = DropHighlightBrush;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }

        e.Handled = true;
    }

    private void Column_DragLeave(object sender, DragEventArgs e)
    {
        if (sender is Border border)
            border.ClearValue(Border.BorderBrushProperty);
    }

    private async void Column_Drop(object sender, DragEventArgs e)
    {
        if (sender is Border border)
            border.ClearValue(Border.BorderBrushProperty);

        if (!e.Data.GetDataPresent(typeof(IssueItem))) return;

        if (e.Data.GetData(typeof(IssueItem)) is IssueItem issue &&
            sender is FrameworkElement element &&
            Enum.TryParse<IssueStatus>(element.Tag?.ToString(), out var targetStatus))
        {
            await _viewModel.MoveToStatusAsync(issue, targetStatus);
        }
    }

    private void ToggleTheme_Click(object sender, RoutedEventArgs e)
    {
        var current = ApplicationThemeManager.GetAppTheme();
        var next = current == ApplicationTheme.Dark ? ApplicationTheme.Light : ApplicationTheme.Dark;
        ApplicationThemeManager.Apply(next);

        var res = System.Windows.Application.Current.Resources;
        if (next == ApplicationTheme.Dark)
        {
            res["BoardPanelBackground"] = new SolidColorBrush(Color.FromRgb(0x20, 0x22, 0x25));
            res["BoardCardBackground"] = new SolidColorBrush(Color.FromRgb(0x2D, 0x2F, 0x34));
            res["BoardBorderBrush"] = new SolidColorBrush(Color.FromRgb(0x3E, 0x42, 0x49));
        }
        else
        {
            res["BoardPanelBackground"] = new SolidColorBrush(Color.FromRgb(0xF4, 0xF5, 0xF7));
            res["BoardCardBackground"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            res["BoardBorderBrush"] = new SolidColorBrush(Color.FromRgb(0xD0, 0xD7, 0xDE));
        }
    }
}