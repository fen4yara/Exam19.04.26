using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Exam.ViewModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace Exam;

public partial class MainWindow : Window
{
    private bool _allowClose;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void TitleBar_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }

    private void Minimize_Click(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private async void Close_Click(object? sender, RoutedEventArgs e)
    {
        if (await ConfirmExitAsync())
        {
            _allowClose = true;
            Close();
        }
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (_allowClose)
        {
            base.OnClosing(e);
            return;
        }

        e.Cancel = true;
        _ = CloseWithPromptAsync();
    }

    private async Task CloseWithPromptAsync()
    {
        if (await ConfirmExitAsync())
        {
            _allowClose = true;
            Close();
        }
    }

    private async Task<bool> ConfirmExitAsync()
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            "Выход",
            "Закрыть приложение «Лавка Матье»?",
            ButtonEnum.YesNo);
        var result = await box.ShowWindowDialogAsync(this);
        return result == ButtonResult.Yes;
    }
}
