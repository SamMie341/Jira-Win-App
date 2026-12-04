using System.Net.Http;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyJira.Application.Interfaces;
using MyJira.Desktop.Services;
using MyJira.Desktop.ViewModels;
using MyJira.Desktop.Views;

namespace MyJira.Desktop;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var apiBaseUrl = config["ApiBaseUrl"] ?? "http://localhost:5252";

        var services = new ServiceCollection();
        services.AddSingleton(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
        services.AddSingleton<SessionService>();
        services.AddSingleton<BoardRealtimeService>();
        services.AddScoped<IAuthService, ApiAuthService>();
        services.AddScoped<IBoardService, ApiBoardService>();
        services.AddScoped<IProjectService, ApiProjectService>();
        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();

        ShowLoginThenMain();
    }

    public void Logout()
    {
        if (_serviceProvider is null) return;

        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        _ = _serviceProvider.GetRequiredService<BoardRealtimeService>().StopAsync();
        _serviceProvider.GetRequiredService<SessionService>().ClearSession();

        var oldMain = MainWindow;
        MainWindow = null;
        oldMain?.Close();

        ShowLoginThenMain();
    }

    private void ShowLoginThenMain()
    {
        if (_serviceProvider is null) return;

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var session = _serviceProvider.GetRequiredService<SessionService>();
        if (!session.TryRestoreSession())
        {
        var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
        if (loginWindow.ShowDialog() != true)
            {
                Shutdown();
                return;
            }            
        }

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        MainWindow = mainWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
