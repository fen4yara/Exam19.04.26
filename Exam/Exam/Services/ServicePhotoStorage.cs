namespace Exam.Services;

/// <summary>Папки «Ресурсы/pr/кастом» и «Ресурсы/pr/косплей» рядом с приложением.</summary>
public static class ServicePhotoStorage
{
    public static string PrRoot => Path.Combine(AppContext.BaseDirectory, "Ресурсы", "pr");

    public static string Folder(bool isCosplayRelated) =>
        Path.Combine(PrRoot, isCosplayRelated ? "косплей" : "кастом");

    /// <summary>Полный путь к файлу превью по имени из БД и типу услуги.</summary>
    public static string? ResolvePreviewPath(string? photoFileName, bool isCosplayRelated)
    {
        if (string.IsNullOrWhiteSpace(photoFileName))
            return null;
        var basename = Path.GetFileName(photoFileName.Trim());
        if (basename.Length == 0)
            return null;

        var primary = Path.Combine(Folder(isCosplayRelated), basename);
        if (File.Exists(primary))
            return primary;

        var alternate = Path.Combine(Folder(!isCosplayRelated), basename);
        return File.Exists(alternate) ? alternate : null;
    }

    /// <summary>Перед сохранением услуги переносит файл в нужную подпапку, если пользователь сменил «косплей».</summary>
    public static void EnsureFileInFolderForCategory(string? photoFileName, bool isCosplayRelated)
    {
        if (string.IsNullOrWhiteSpace(photoFileName))
            return;
        var basename = Path.GetFileName(photoFileName.Trim());
        if (basename.Length == 0)
            return;

        var targetDir = Folder(isCosplayRelated);
        Directory.CreateDirectory(targetDir);
        var target = Path.Combine(targetDir, basename);
        if (File.Exists(target))
            return;

        var wrong = Path.Combine(Folder(!isCosplayRelated), basename);
        if (!File.Exists(wrong))
            return;

        try
        {
            File.Move(wrong, target);
        }
        catch
        {
            File.Copy(wrong, target, overwrite: false);
        }
    }

    public static string SanitizeBasename(string name)
    {
        var baseName = Path.GetFileName(name.Trim());
        if (baseName.Length == 0)
            return "photo.png";
        var invalid = Path.GetInvalidFileNameChars();
        var chars = baseName.Select(c => invalid.Contains(c) ? '_' : c).ToArray();
        var s = new string(chars);
        return s.Length > 200 ? s[..200] : s;
    }

    public static string PickUniqueDestinationPath(string targetDir, string desiredBasename)
    {
        Directory.CreateDirectory(targetDir);
        var ext = Path.GetExtension(desiredBasename);
        var stem = Path.GetFileNameWithoutExtension(desiredBasename);
        if (string.IsNullOrEmpty(stem))
            stem = "photo";
        if (string.IsNullOrEmpty(ext))
            ext = ".png";

        var candidate = Path.Combine(targetDir, stem + ext);
        if (!File.Exists(candidate))
            return candidate;

        for (var i = 0; i < 1000; i++)
        {
            var name = $"{stem}_{Guid.NewGuid():N[..8]}{ext}";
            candidate = Path.Combine(targetDir, name);
            if (!File.Exists(candidate))
                return candidate;
        }

        return Path.Combine(targetDir, $"{stem}_{DateTime.UtcNow.Ticks}{ext}");
    }
}
