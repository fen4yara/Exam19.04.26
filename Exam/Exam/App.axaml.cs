using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Exam.Services;
using Exam.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Exam;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        services.AddSingleton<UserSession>();
        services.AddSingleton<AuthService>();
        services.AddSingleton<ServiceRepository>();
        services.AddSingleton<CatalogImageResolver>();
        services.AddSingleton<LoginViewModel>();
        services.AddSingleton<MainWindowViewModel>(sp =>
            new MainWindowViewModel(
                sp.GetRequiredService<LoginViewModel>(),
                sp.GetRequiredService<UserSession>(),
                () => sp.GetRequiredService<ServicesPageViewModel>()));
        services.AddTransient(sp =>
            new ServicesPageViewModel(
                sp.GetRequiredService<ServiceRepository>(),
                sp.GetRequiredService<CatalogImageResolver>(),
                sp.GetRequiredService<UserSession>(),
                sp.GetRequiredService<MainWindowViewModel>().ReturnToLogin));

        Services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<MainWindowViewModel>()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
