using AuditLoggingService.Domain;
using Xunit;

namespace AuditLoggingService.Tests;

public sealed class AuditLoggingRecordTests
{
    [Fact]
    public void NewRecordHasIdentityAndCreatedTimestamp()
    {
        var record = new AuditLoggingRecord { Code = "BASE-001" };
        Assert.NotEqual(Guid.Empty, record.Id);
        Assert.True(record.CreatedAtUtc <= DateTimeOffset.UtcNow);
    }
}
