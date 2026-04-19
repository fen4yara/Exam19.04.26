using Avalonia.Controls;
using Avalonia.Input;
using Exam.ViewModels;

namespace Exam.Views;

public partial class ServicesPage : UserControl
{
    private bool _dataInitialized;

    public ServicesPage()
    {
        InitializeComponent();
        // Loaded может произойти до того, как ContentPresenter выставит DataContext = ViewModel —
        // тогда список не загружается, а после смены DC событие Loaded уже не повторится.
        AttachedToVisualTree += (_, _) => TryBeginLoad();
        DataContextChanged += (_, _) => TryBeginLoad();
    }

    private void TryBeginLoad()
    {
        if (_dataInitialized)
            return;
        if (DataContext is not ServicesPageViewModel vm)
            return;
        if (TopLevel.GetTopLevel(this) is not Window w)
            return;

        _dataInitialized = true;
        vm.AttachOwner(w);
        _ = vm.LoadInitialAsync();
    }

    private void SearchBox_OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;
        if (DataContext is ServicesPageViewModel vm)
            vm.ApplyFiltersCommand.Execute(null);
    }

}
