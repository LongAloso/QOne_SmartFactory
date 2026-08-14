using GageService.Domain;
using Xunit;

namespace GageService.Tests;

public sealed class GageRecordTests
{
    [Fact]
    public void NewRecordHasIdentityAndCreatedTimestamp()
    {
        var record = new GageRecord { Code = "BASE-001" };
        Assert.NotEqual(Guid.Empty, record.Id);
        Assert.True(record.CreatedAtUtc <= DateTimeOffset.UtcNow);
    }
}
