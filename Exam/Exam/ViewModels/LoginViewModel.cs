using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Exam.Services;

namespace Exam.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _auth;
    private readonly UserSession _session;

    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public event Action? LoginSucceeded;

    public LoginViewModel(AuthService auth, UserSession session)
    {
        _auth = auth;
        _session = session;
    }

    public void ResetForm()
    {
        Password = "";
        ErrorMessage = null;
    }

    [RelayCommand]
    private async Task Login()
    {
        ErrorMessage = null;
        var user = await _auth.LoginAsync(Email, Password);
        if (user is null)
        {
            ErrorMessage = "Неверный email или пароль.";
            return;
        }

        _session.SetUser(user);
        LoginSucceeded?.Invoke();
    }
}
