using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace MyJira.Desktop.Services;

public interface IDialogService
{

    bool Confirm (string message, string title = "ຢືນຢັນການລົບ");
    void ShowInfo(string message, string title = "ແຈ້ງເຕືອນ");
}

public class WpfDialogService : IDialogService
{
    public bool Confirm(string message, string title = "ຢືນຢັນການລົບ") => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
    public void ShowInfo(string message, string title = "ແຈ້ງເຕືອນ") => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
}
