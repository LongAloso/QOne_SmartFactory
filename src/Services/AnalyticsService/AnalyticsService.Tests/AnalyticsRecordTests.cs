using AnalyticsService.Domain;
using Xunit;

namespace AnalyticsService.Tests;

public sealed class AnalyticsRecordTests
{
    [Fact]
    public void NewRecordHasIdentityAndCreatedTimestamp()
    {
        var record = new AnalyticsRecord { Code = "BASE-001" };
        Assert.NotEqual(Guid.Empty, record.Id);
        Assert.True(record.CreatedAtUtc <= DateTimeOffset.UtcNow);
    }
}
