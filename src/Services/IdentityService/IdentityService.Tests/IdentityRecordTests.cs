using IdentityService.Domain;
using Xunit;

namespace IdentityService.Tests;

public sealed class IdentityRecordTests
{
    [Fact]
    public void NewRecordHasIdentityAndCreatedTimestamp()
    {
        var record = new IdentityRecord { Code = "BASE-001" };
        Assert.NotEqual(Guid.Empty, record.Id);
        Assert.True(record.CreatedAtUtc <= DateTimeOffset.UtcNow);
    }
}
