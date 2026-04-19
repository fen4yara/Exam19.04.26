using System.Collections.ObjectModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Exam.Models;
using Exam.Services;

namespace Exam.ViewModels;

public partial class ServicesPageViewModel : ObservableObject
{
    private readonly ServiceRepository _repository;
    private readonly CatalogImageResolver _catalogImages;
    private readonly UserSession _session;
    private readonly Action _returnToLogin;
    private Window? _owner;

    private bool _collectionOptionsLoaded;
    private bool _filtersInitializing;

    [ObservableProperty] private ObservableCollection<ServiceListItem> _rows = new();
    [ObservableProperty] private ServiceListItem? _selectedRow;
    [ObservableProperty] private int _currentPage = 1;
    [ObservableProperty] private int _totalPages = 1;
    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private bool _sortAscending = true;
    [ObservableProperty] private string _statusText = "";
    [ObservableProperty] private string _paginationRangeText = "";
    [ObservableProperty] private bool _canEditServices;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasLoadError))]
    private string? _loadError;

    [ObservableProperty] private int _selectedTabIndex;
    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private string? _selectedCollectionFilter = "Все";

    public bool HasLoadError => !string.IsNullOrWhiteSpace(LoadError);

    /// <summary>Как в макете Word: по 3 карточки на страницу.</summary>
    public int PageSize { get; } = 3;

    public ObservableCollection<string> CollectionFilterOptions { get; } = new();

    public ServicesPageViewModel(
        ServiceRepository repository,
        CatalogImageResolver catalogImages,
        UserSession session,
        Action returnToLogin)
    {
        _repository = repository;
        _catalogImages = catalogImages;
        _session = session;
        _returnToLogin = returnToLogin;
        _canEditServices = session.CanEditServices;
    }

    public void AttachOwner(Window owner) => _owner = owner;

    public Task LoadInitialAsync() => ReloadDataCoreAsync();

    private ServiceQuery BuildQuery() =>
        new(
            SelectedTabIndex,
            string.IsNullOrWhiteSpace(SearchText) ? null : SearchText.Trim(),
            SelectedCollectionFilter is null or "" or "Все" ? null : SelectedCollectionFilter.Trim());

    private async Task EnsureCollectionFilterOptionsAsync()
    {
        if (_collectionOptionsLoaded)
            return;

        _filtersInitializing = true;
        var cols = await _repository.GetCollectionsAsync();
        CollectionFilterOptions.Clear();
        CollectionFilterOptions.Add("Все");
        foreach (var c in cols.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase))
            CollectionFilterOptions.Add(c.Name);
        SelectedCollectionFilter = "Все";
        _collectionOptionsLoaded = true;
        _filtersInitializing = false;
    }

    partial void OnSelectedTabIndexChanged(int value)
    {
        if (!_collectionOptionsLoaded)
            return;
        _ = ApplyFiltersFromUiAsync();
    }

    partial void OnSelectedCollectionFilterChanged(string? value)
    {
        if (_filtersInitializing || !_collectionOptionsLoaded)
            return;
        _ = ApplyFiltersFromUiAsync();
    }

    /// <summary>Сброс на 1-ю страницу и пересчёт с учётом вкладки / коллекции / поиска.</summary>
    private async Task ApplyFiltersFromUiAsync()
    {
        CurrentPage = 1;
        await RefreshCountsAndPageCoreAsync();
    }

    [RelayCommand]
    private async Task ApplyFilters()
    {
        CurrentPage = 1;
        await RefreshCountsAndPageCoreAsync();
    }

    /// <summary>Кнопка «Обновить» — отдельное имя, чтобы не пересекаться с системными членами и async-блокировкой.</summary>
    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task ReloadData() => ReloadDataCoreAsync();

    private async Task ReloadDataCoreAsync()
    {
        LoadError = null;
        try
        {
            await EnsureCollectionFilterOptionsAsync();
            await RefreshCountsAndPageCoreAsync();
        }
        catch (Exception ex)
        {
            LoadError = $"Ошибка БД: {ex.Message}";
            Rows.Clear();
            StatusText = "Не удалось загрузить данные.";
            PaginationRangeText = "—";
        }
    }

    private async Task RefreshCountsAndPageCoreAsync()
    {
        LoadError = null;
        try
        {
            TotalCount = await _repository.CountAsync(BuildQuery());
            TotalPages = Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
            if (CurrentPage > TotalPages)
                CurrentPage = TotalPages;
            if (CurrentPage < 1)
                CurrentPage = 1;
            await LoadPageAsync();
        }
        catch (Exception ex)
        {
            LoadError = $"Ошибка БД: {ex.Message}";
            Rows.Clear();
            StatusText = $"Всего в базе: {TotalCount} · страница {CurrentPage} из {TotalPages} (строки не загружены)";
            PaginationRangeText = "—";
        }
    }

    private async Task LoadPageAsync()
    {
        LoadError = null;
        try
        {
            var items = await _repository.GetPageAsync(CurrentPage, PageSize, SortAscending, BuildQuery());
            _catalogImages.AssignThumbnails(items);
            Rows.Clear();
            foreach (var item in items)
                Rows.Add(item);
            UpdatePaginationDisplay(items);
        }
        catch (Exception ex)
        {
            LoadError = $"Ошибка БД: {ex.Message}";
            Rows.Clear();
            PaginationRangeText = "—";
            StatusText = $"Всего в базе: {TotalCount} · страница {CurrentPage} из {TotalPages} (строки не загружены)";
        }
    }

    private void UpdatePaginationDisplay(IReadOnlyList<ServiceListItem> items)
    {
        if (TotalCount == 0)
            PaginationRangeText = "0 из 0";
        else if (items.Count == 0)
            PaginationRangeText = $"нет записей (всего {TotalCount})";
        else
        {
            var start = (CurrentPage - 1) * PageSize + 1;
            var end = start + items.Count - 1;
            PaginationRangeText = $"{start}-{end} из {TotalCount}";
        }

        StatusText = $"Сортировка по названию: {(SortAscending ? "А→Я" : "Я→А")}";
    }

    [RelayCommand]
    private async Task FirstPage()
    {
        CurrentPage = 1;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task PrevPage()
    {
        if (CurrentPage > 1)
            CurrentPage--;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task NextPage()
    {
        if (CurrentPage < TotalPages)
            CurrentPage++;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task LastPage()
    {
        CurrentPage = TotalPages;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task ToggleSort()
    {
        SortAscending = !SortAscending;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task Add()
    {
        if (!_session.CanEditServices || _owner is null)
            return;
        var dlg = new Views.ServiceEditWindow();
        var vm = new ServiceEditViewModel(_repository, null);
        await vm.LoadCollectionsAsync();
        dlg.DataContext = vm;
        vm.AttachOwner(dlg);
        await dlg.ShowDialog(_owner);
        await ReloadDataCoreAsync();
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (!_session.CanEditServices || SelectedRow is null || _owner is null)
            return;
        var dlg = new Views.ServiceEditWindow();
        var vm = new ServiceEditViewModel(_repository, SelectedRow);
        await vm.LoadCollectionsAsync();
        dlg.DataContext = vm;
        vm.AttachOwner(dlg);
        await dlg.ShowDialog(_owner);
        await ReloadDataCoreAsync();
    }

    [RelayCommand]
    private void Logout() => _returnToLogin();
}
