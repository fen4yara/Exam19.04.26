namespace Exam.Core;

/// <summary>
/// Логика отображения и проверки времени последнего изменения (для unit-тестов и UI).
/// </summary>
public static class LastModifiedTimeHelper
{
    public static DateTimeOffset UtcNowForModification(DateTimeOffset? clock = null) =>
        clock ?? DateTimeOffset.UtcNow;

    public static string FormatLocal(DateTimeOffset utcInstant, TimeZoneInfo? tz = null)
    {
        tz ??= TimeZoneInfo.Local;
        var local = TimeZoneInfo.ConvertTime(utcInstant, tz);
        return local.ToString("g");
    }

    public static bool IsOlderThan(DateTimeOffset lastModifiedUtc, TimeSpan maxAge, DateTimeOffset referenceUtc) =>
        referenceUtc - lastModifiedUtc > maxAge;

    public static DateTimeOffset ApplyUpdateTimestamp(DateTimeOffset previousUtc, DateTimeOffset newUtc) => newUtc;
}
