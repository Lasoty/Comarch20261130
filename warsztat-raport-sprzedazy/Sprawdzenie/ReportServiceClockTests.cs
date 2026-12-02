using NUnit.Framework;
using RaportSprzedazy;

namespace Sprawdzenie;

[TestFixture]
public sealed class ReportServiceClockTests
{
    [Test]
    public async Task GenerateAsync_FixedClock_ReturnsExpectedTimeAndTotals()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);
        var day = new DateOnly(2026, 11, 30);
        var service = new ReportService(
            new MemorySource(new Order("T1", day, "Test", OrderStatus.Paid, [new(2, 12.50m)])),
            new MemorySource(),
            new FixedClock(now));

        // Act
        SalesReport result = await service.GenerateAsync(day, default);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.GeneratedAtUtc, Is.EqualTo(now));
            Assert.That(result.Day, Is.EqualTo(day));
            Assert.That(result.OrderCount, Is.EqualTo(1));
            Assert.That(result.Revenue, Is.EqualTo(25m));
            Assert.That(result.Regions, Is.EqualTo(new[] { new RegionRow("Test", 1, 25m) }));
        });
    }
}

internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

internal sealed class MemorySource(params Order[] orders) : IOrderSource
{
    public Task<Order[]> ReadAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        return Task.FromResult(orders);
    }
}
