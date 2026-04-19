using System.Collections.ObjectModel;
using System.IO;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Exam.Models;
using Exam.Services;

namespace Exam.ViewModels;

public partial class ServiceEditViewModel : ObservableObject
{
    private readonly ServiceRepository _repository;
    private readonly ServiceListItem? _existing;
    private Window? _owner;

    [ObservableProperty] private int _id;
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private string? _description;
    [ObservableProperty] private CollectionItemDto? _selectedCollection;
    [ObservableProperty] private decimal _price;
    [ObservableProperty] private int _durationMinutes = 60;
    [ObservableProperty] private bool _isHolidayRelated;
    [ObservableProperty] private bool _isCosplayRelated;
    [ObservableProperty] private string _title = "Услуга";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PhotoPreviewFullPath))]
    private string? _photoFileName;

    public ObservableCollection<CollectionItemDto> Collections { get; } = new();

    /// <summary>Полный путь к файлу для превью в окне редактирования.</summary>
    public string? PhotoPreviewFullPath =>
        ServicePhotoStorage.ResolvePreviewPath(PhotoFileName, IsCosplayRelated);

    public ServiceEditViewModel(ServiceRepository repository, ServiceListItem? existing)
    {
        _repository = repository;
        _existing = existing;
        if (existing is not null)
        {
            Id = existing.Id;
            Name = existing.Name;
            Description = existing.Description;
            Price = existing.Price;
            DurationMinutes = existing.DurationMinutes;
            IsHolidayRelated = existing.IsHolidayRelated;
            IsCosplayRelated = existing.IsCosplayRelated;
            PhotoFileName = string.IsNullOrWhiteSpace(existing.PhotoFileName)
                ? null
                : Path.GetFileName(existing.PhotoFileName);
            Title = "Редактирование услуги";
        }
        else
        {
            Title = "Новая услуга";
        }
    }

    public void AttachOwner(Window owner) => _owner = owner;

    partial void OnIsCosplayRelatedChanged(bool value) =>
        OnPropertyChanged(nameof(PhotoPreviewFullPath));

    public async Task LoadCollectionsAsync()
    {
        var cols = await _repository.GetCollectionsAsync();
        Collections.Clear();
        foreach (var c in cols)
            Collections.Add(c);

        if (_existing is not null)
        {
            SelectedCollection = cols.FirstOrDefault(x => x.Name == _existing.CollectionName)
                ?? cols.FirstOrDefault();
        }
        else
            SelectedCollection = cols.FirstOrDefault();
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        if (_owner is null)
            return;

        var files = await _owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Изображения")
                {
                    Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp", "*.bmp"]
                }
            ]
        });

        if (files.Count == 0)
            return;

        var picked = files[0];
        var targetDir = ServicePhotoStorage.Folder(IsCosplayRelated);
        var safeName = ServicePhotoStorage.SanitizeBasename(picked.Name);
        var destPath = ServicePhotoStorage.PickUniqueDestinationPath(targetDir, safeName);

        var local = picked.TryGetLocalPath();
        if (local is not null)
            File.Copy(local, destPath, overwrite: false);
        else
        {
            await using var read = await picked.OpenReadAsync();
            await using var write = File.Create(destPath);
            await read.CopyToAsync(write);
        }

        PhotoFileName = Path.GetFileName(destPath);
    }

    [RelayCommand]
    private void ClearPhoto() => PhotoFileName = null;

    public async Task<bool> PersistAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
            return false;

        var collectionId = SelectedCollection?.Id ?? Collections.FirstOrDefault()?.Id ?? 0;
        if (collectionId == 0)
            return false;

        var photo = string.IsNullOrWhiteSpace(PhotoFileName)
            ? null
            : Path.GetFileName(PhotoFileName.Trim());

        ServicePhotoStorage.EnsureFileInFolderForCategory(photo, IsCosplayRelated);

        if (_existing is null)
        {
            await _repository.InsertAsync(
                Name.Trim(),
                Description,
                collectionId,
                Price,
                DurationMinutes,
                IsHolidayRelated,
                IsCosplayRelated,
                photo);
        }
        else
        {
            await _repository.UpdateAsync(
                Id,
                Name.Trim(),
                Description,
                collectionId,
                Price,
                DurationMinutes,
                IsHolidayRelated,
                IsCosplayRelated,
                photo);
        }

        return true;
    }
}
