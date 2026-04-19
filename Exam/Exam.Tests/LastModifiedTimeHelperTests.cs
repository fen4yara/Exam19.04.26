using Exam.Core;

namespace Exam.Tests;

public class LastModifiedTimeHelperTests
{
    [Fact]
    public void UtcNowForModification_uses_clock_when_provided()
    {
        var fixedClock = DateTimeOffset.Parse("2024-01-15T12:00:00Z");
        var actual = LastModifiedTimeHelper.UtcNowForModification(fixedClock);
        Assert.Equal(fixedClock, actual);
    }

    [Fact]
    public void IsOlderThan_detects_stale_record()
    {
        var last = DateTimeOffset.Parse("2024-01-01T00:00:00Z");
        var reference = DateTimeOffset.Parse("2024-01-10T00:00:00Z");
        Assert.True(LastModifiedTimeHelper.IsOlderThan(last, TimeSpan.FromDays(5), reference));
        Assert.False(LastModifiedTimeHelper.IsOlderThan(last, TimeSpan.FromDays(20), reference));
    }

    [Fact]
    public void ApplyUpdateTimestamp_returns_new_value()
    {
        var prev = DateTimeOffset.Parse("2024-01-01T00:00:00Z");
        var next = DateTimeOffset.Parse("2024-02-01T00:00:00Z");
        Assert.Equal(next, LastModifiedTimeHelper.ApplyUpdateTimestamp(prev, next));
    }
}
