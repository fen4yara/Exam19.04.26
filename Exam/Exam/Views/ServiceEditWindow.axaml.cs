using Avalonia.Controls;
using Avalonia.Interactivity;
using Exam.ViewModels;

namespace Exam.Views;

public partial class ServiceEditWindow : Window
{
    public ServiceEditWindow()
    {
        InitializeComponent();
    }

    private void Window_OnOpened(object? sender, EventArgs e)
    {
        if (DataContext is ServiceEditViewModel vm)
            vm.AttachOwner(this);
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ServiceEditViewModel vm && await vm.PersistAsync())
            Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
