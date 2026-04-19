using CommunityToolkit.Mvvm.ComponentModel;
using Exam.Services;

namespace Exam.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly LoginViewModel _loginViewModel;
    private readonly UserSession _session;
    private readonly Func<ServicesPageViewModel> _servicesFactory;

    [ObservableProperty] private object _currentContent;

    public MainWindowViewModel(
        LoginViewModel loginViewModel,
        UserSession session,
        Func<ServicesPageViewModel> servicesFactory)
    {
        _loginViewModel = loginViewModel;
        _session = session;
        _servicesFactory = servicesFactory;
        _currentContent = loginViewModel;

        _loginViewModel.LoginSucceeded += OnLoginSucceeded;
    }

    private void OnLoginSucceeded()
    {
        CurrentContent = _servicesFactory();
    }

    public void ReturnToLogin()
    {
        _session.Clear();
        CurrentContent = _loginViewModel;
        _loginViewModel.ResetForm();
    }
}
