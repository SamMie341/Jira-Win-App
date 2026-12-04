using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyJira.Application.Interfaces;
using MyJira.Desktop.Services;

namespace MyJira.Desktop.ViewModels;

public partial class LoginViewModel(IAuthService authService, SessionService sessionService) : ObservableObject
{
    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _rememberMe = true;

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

    [ObservableProperty]
    private string _loadingMessage = "ກຳລັງເຂົ້າສູ່ລະບົບ...";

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
        LoadingMessage = IsRegisterMode ? "ກຳລັງສະໝັກສະມາຊິກ..." : "ກຳລັງເຂົ້າສູ່ລະບົບ...";
        IsBusy = true;
        try
        {
            var result = IsRegisterMode
                ? await authService.RegisterAsync(Username, DisplayName, Password)
                : await authService.LoginAsync(Username, Password);

            if (!result.Success)
            {
                ErrorMessage = result.Error ?? "ເຂົ້າສູ່ລະບົບບໍ່ສຳເລັດ";
                return;
            }

            if (RememberMe)
                sessionService.SaveSession();

            LoginSucceeded?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"ເຊື່ອມຕໍ່ API ບໍ່ໄດ້: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
