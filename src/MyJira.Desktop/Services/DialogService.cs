using System.Windows;
using System.Windows.Controls;
using Wpf.Ui.Controls;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;
using MessageBoxResult = System.Windows.MessageBoxResult;
using TextBlock = System.Windows.Controls.TextBlock;
using TextBox = Wpf.Ui.Controls.TextBox;

namespace MyJira.Desktop.Services;

public interface IDialogService
{
    bool Confirm(string message, string title = "ຢືນຢັນການລົບ");
    void ShowInfo(string message, string title = "ແຈ້ງເຕືອນ");
    string? Prompt(string message, string title, string defaultValue = "");
}

public class WpfDialogService : IDialogService
{
    public bool Confirm(string message, string title = "ຢືນຢັນການລົບ")
        => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

    public void ShowInfo(string message, string title = "ແຈ້ງເຕືອນ")
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

    public string? Prompt(string message, string title, string defaultValue = "")
    {
        var owner = System.Windows.Application.Current.MainWindow;
        var dialog = new FluentWindow
        {
            Title = title,
            Width = 380,
            Height = 200,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = owner is not null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen,
            Owner = owner,
            ExtendsContentIntoTitleBar = true,
            WindowBackdropType = WindowBackdropType.Mica
        };

        var input = new TextBox { Text = defaultValue, Margin = new Thickness(0, 8, 0, 14) };
        input.SelectAll();

        var saveBtn = new Wpf.Ui.Controls.Button { Content = "Save", Appearance = ControlAppearance.Primary, IsDefault = true, Padding = new Thickness(16, 6, 16, 6) };
        var cancelBtn = new Wpf.Ui.Controls.Button { Content = "Cancel", IsCancel = true, Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(14, 6, 14, 6) };

        saveBtn.Click += (_, _) => dialog.DialogResult = true;

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(cancelBtn);
        buttons.Children.Add(saveBtn);

        var body = new StackPanel { Margin = new Thickness(18, 8, 18, 16) };
        body.Children.Add(new TextBlock { Text = message, FontWeight = FontWeights.SemiBold });
        body.Children.Add(input);
        body.Children.Add(buttons);

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

        var titleBar = new TitleBar { Title = title, ShowMaximize = false, ShowMinimize = false };
        Grid.SetRow(titleBar, 0);
        Grid.SetRow(body, 1);
        root.Children.Add(titleBar);
        root.Children.Add(body);

        dialog.Content = root;
        dialog.Loaded += (_, _) => input.Focus();

        return dialog.ShowDialog() == true ? input.Text : null;
    }
}
