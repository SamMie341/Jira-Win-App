using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyJira.Application.Interfaces;

namespace MyJira.Desktop.ViewModels;

public partial class LoginViewModel(IAuthService authService) : ObservableObject
{
    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderTitle))]
    [NotifyPropertyChangedFor(nameof(SubmitButtonText))]
    [NotifyPropertyChangedFor(nameof(ToggleModeText))]
    private bool _isRegisterMode;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    public string HeaderTitle => IsRegisterMode ? "Create Account" : "Sign In to MyJira";
    public string SubmitButtonText => IsRegisterMode ? "Register" : "Sign In";
    public string ToggleModeText => IsRegisterMode ? "มีบัญชีแล้ว? กลับไปเข้าสู่ระบบ" : "ยังไม่มีบัญชี? สมัครสมาชิกใหม่";
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public event Action? LoginSucceeded;

    [RelayCommand]
    public void ToggleMode()
    {
        IsRegisterMode = !IsRegisterMode;
        ErrorMessage = string.Empty;
    }

    [RelayCommand]
    public async Task SubmitAsync()
    {
        if (IsBusy) return;

        ErrorMessage = string.Empty;
        IsBusy = true;
        try
        {
            var result = IsRegisterMode
                ? await authService.RegisterAsync(Username, DisplayName, Password)
                : await authService.LoginAsync(Username, Password);

            if (!result.Success)
            {
                ErrorMessage = result.Error ?? "เข้าสู่ระบบไม่สำเร็จ";
                return;
            }

            LoginSucceeded?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"เชื่อมต่อ API ไม่ได้: {ex.Message}\n(กรุณารัน MyJira.Api ก่อน)";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
