using CommunityToolkit.Mvvm.ComponentModel;

namespace Exam.Models;

public partial class ServiceListItem : ObservableObject
{
    [ObservableProperty] private int _id;
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private string? _description;
    [ObservableProperty] private string _collectionName = "";
    [ObservableProperty] private decimal _price;
    [ObservableProperty] private int _durationMinutes;
    [ObservableProperty] private bool _isHolidayRelated;
    [ObservableProperty] private bool _isCosplayRelated;
    /// <summary>Имя файла в «Ресурсы/pr/кастом» или «.../косплей»; null — автоподбор из пула.</summary>
    [ObservableProperty] private string? _photoFileName;
    [ObservableProperty] private DateTimeOffset _lastModifiedAt;

    /// <summary>Путь к файлу из «Ресурсы/Кастом» или «Ресурсы/Косплей»; задаётся после загрузки страницы.</summary>
    [ObservableProperty] private string? _thumbnailLocalPath;
}
