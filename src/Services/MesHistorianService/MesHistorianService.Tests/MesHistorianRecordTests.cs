using MesHistorianService.Domain;
using Xunit;

namespace MesHistorianService.Tests;

public sealed class MesHistorianRecordTests
{
    [Fact]
    public void NewRecordHasIdentityAndCreatedTimestamp()
    {
        var record = new MesHistorianRecord { Code = "BASE-001" };
        Assert.NotEqual(Guid.Empty, record.Id);
        Assert.True(record.CreatedAtUtc <= DateTimeOffset.UtcNow);
    }
}
