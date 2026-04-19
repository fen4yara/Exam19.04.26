using Exam.Models;

namespace Exam.Services;

/// <summary>
/// Миниатюры: «Ресурсы/pr/Кастом» и «Ресурсы/pr/Косплей» (копируются рядом с .exe).
/// Для каждой услуги выбирается файл по кругу из соответствующей подпапки.
/// </summary>
public sealed class CatalogImageResolver
{
    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".webp", ".bmp"];

    private static string PrRoot =>
        Path.Combine(AppContext.BaseDirectory, "Ресурсы", "pr");

    public void AssignThumbnails(IReadOnlyList<ServiceListItem> items)
    {
        var custom = ListImagePaths(Path.Combine(PrRoot, "кастом"));
        var cosplay = ListImagePaths(Path.Combine(PrRoot, "косплей"));

        foreach (var item in items)
        {
            var pool = item.IsCosplayRelated ? cosplay : custom;
            var direct = ServicePhotoStorage.ResolvePreviewPath(item.PhotoFileName, item.IsCosplayRelated);
            if (!string.IsNullOrEmpty(direct))
                item.ThumbnailLocalPath = direct;
            else
                item.ThumbnailLocalPath = pool.Count == 0
                    ? null
                    : pool[Math.Abs(item.Id - 1) % pool.Count];
        }
    }

    private static List<string> ListImagePaths(string directory)
    {
        if (!Directory.Exists(directory))
            return [];

        return Directory.EnumerateFiles(directory, "*.*", SearchOption.TopDirectoryOnly)
            .Where(p => Extensions.Contains(Path.GetExtension(p), StringComparer.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
