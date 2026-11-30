using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MyJira.Desktop.ViewModels;
using MyJira.Domain.Entities;

namespace MyJira.Desktop.Controls;

public partial class IssueCardControl : UserControl
{
    private Point? _dragStartPoint;

    public IssueCardControl()
    {
        InitializeComponent();
    }

    private void Card_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (IsInsideButton(e.OriginalSource as DependencyObject))
        {
            _dragStartPoint = null;
            return;
        }

        _dragStartPoint = e.GetPosition(null);
    }

    private void Card_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (_dragStartPoint is null || e.LeftButton != MouseButtonState.Pressed)
            return;

        Point currentPos = e.GetPosition(null);
        Vector diff = _dragStartPoint.Value - currentPos;

        if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
            Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
        {
            if (DataContext is IssueItem issue)
            {
                _dragStartPoint = null;
                var data = new DataObject(typeof(IssueItem), issue);
                DragDrop.DoDragDrop(this, data, DragDropEffects.Move);
            }
        }
    }

    private void Card_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        // ถ้าปล่อยเมาส์โดยที่ไม่ได้เริ่ม Drag แปลว่าเป็นการ "คลิกเลือกการ์ด"
        if (_dragStartPoint is not null && DataContext is IssueItem issue)
        {
            _dragStartPoint = null;
            if (Window.GetWindow(this)?.DataContext is MainViewModel vm)
            {
                vm.SelectIssueCommand.Execute(issue);
            }
            return;
        }

        _dragStartPoint = null;
    }

    private static bool IsInsideButton(DependencyObject? source)
    {
        while (source is not null)
        {
            if (source is Button) return true;
            source = source is Visual or Visual3D
                ? VisualTreeHelper.GetParent(source)
                : LogicalTreeHelper.GetParent(source);
        }
        return false;
    }
}