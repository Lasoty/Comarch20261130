using NUnit.Framework;
using RaportSprzedazy;

namespace Sprawdzenie;

[TestFixture]
public sealed class ReportServiceTests
{
    private static readonly DateOnly Day = new(2026, 11, 30);

    [Test]
    public async Task LoadOrdersAsync_TwoSources_StartsBothBeforeAwaitingAndCombinesResults()
    {
        var first = new ControlledSource();
        var second = new ControlledSource();
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        Task<Order[]> pending = CreateService(first, second).LoadOrdersAsync(stop.Token);

        try
        {
            Assert.Multiple(() =>
            {
                Assert.That(first.Started, Is.True, "Pierwsze zrodlo powinno rozpoczac odczyt.");
                Assert.That(second.Started, Is.True, "Drugie zrodlo powinno rozpoczac odczyt przed zakonczeniem pierwszego.");
            });
        }
        finally
        {
            first.Complete([new("A", Day, "A", OrderStatus.Paid, [])]);
            second.Complete([new("B", Day, "B", OrderStatus.Paid, [])]);
        }

        Order[] result = await pending.WaitAsync(TimeSpan.FromSeconds(3));
        Assert.That(result.Select(order => order.Id), Is.EquivalentTo(new[] { "A", "B" }));
    }

    [Test]
    public void LoadOrdersAsync_Cancelled_PropagatesTokenToBothSources()
    {
        using var stop = new CancellationTokenSource();
        var first = new ControlledSource();
        var second = new ControlledSource();
        Task<Order[]> pending = CreateService(first, second).LoadOrdersAsync(stop.Token);

        try
        {
            Assert.Multiple(() =>
            {
                Assert.That(first.Started, Is.True);
                Assert.That(second.Started, Is.True);
                Assert.That(first.Token, Is.EqualTo(stop.Token));
                Assert.That(second.Token, Is.EqualTo(stop.Token));
            });

            stop.Cancel();
            Assert.CatchAsync<OperationCanceledException>(
                () => pending.WaitAsync(TimeSpan.FromSeconds(3)));
        }
        finally
        {
            stop.Cancel();
            first.Complete([]);
            second.Complete([]);
        }
    }

    [Test]
    public void GenerateAsync_SourceFails_PropagatesErrorInsteadOfReturningPartialReport()
    {
        var failure = new IOException("Zrodlo niedostepne.");
        var service = CreateService(new FailedSource(failure), new MemorySource());

        IOException? actual = Assert.ThrowsAsync<IOException>(
            () => service.GenerateAsync(Day, default));

        Assert.That(actual, Is.SameAs(failure));
    }

    [Test]
    public void BuildRows_MixedOrders_FiltersGroupsAndSortsRegions()
    {
        Order[] orders =
        [
            new("1", Day, "B", OrderStatus.Paid, [new(2, 10.25m), new(1, 0.50m)]),
            new("2", Day, "A", OrderStatus.Shipped, [new(1, 21m)]),
            new("3", Day, "B", OrderStatus.Shipped, [new(3, 7m)]),
            new("4", Day, "C", OrderStatus.Paid, [new(2, 10.50m)]),
            new("5", Day, "X", OrderStatus.Pending, [new(1, 999m)]),
            new("6", Day, "X", OrderStatus.Cancelled, [new(1, 999m)]),
            new("7", Day.AddDays(-1), "X", OrderStatus.Paid, [new(1, 999m)]),
            new("8", Day.AddDays(1), "X", OrderStatus.Shipped, [new(1, 999m)])
        ];
        RegionRow[] expected = [new("B", 2, 42m), new("A", 1, 21m), new("C", 1, 21m)];

        RegionRow[] result = ReportService.BuildRows(orders, Day);

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public async Task GenerateAsync_NoMatchingOrders_ReturnsEmptyRegionsAndZeroTotals()
    {
        var service = CreateService(
            new MemorySource(new Order("1", Day, "X", OrderStatus.Pending, [new(1, 9m)])),
            new MemorySource());

        SalesReport report = await service.GenerateAsync(Day, default);

        Assert.Multiple(() =>
        {
            Assert.That(report.Regions, Is.Empty);
            Assert.That(report.OrderCount, Is.Zero);
            Assert.That(report.Revenue, Is.Zero);
        });
    }

    [Test]
    [Category("Integration")]
    public async Task GenerateAsync_XmlSources_ProducesExpectedReport()
    {
        string data = Path.Combine(AppContext.BaseDirectory, "Data");
        var service = CreateService(
            new XmlOrderSource(Path.Combine(data, "web.xml"), TimeSpan.Zero),
            new XmlOrderSource(Path.Combine(data, "store.xml"), TimeSpan.Zero));
        RegionRow[] expected =
        [
            new("Polnoc", 2, 400m), new("Poludnie", 2, 400m),
            new("Wschod", 1, 50.50m), new("Zachod", 2, 50.50m)
        ];

        SalesReport report = await service.GenerateAsync(Day, default);

        Assert.Multiple(() =>
        {
            Assert.That(report.Regions, Is.EqualTo(expected));
            Assert.That(report.OrderCount, Is.EqualTo(7));
            Assert.That(report.Revenue, Is.EqualTo(901m));
        });
    }

    private static ReportService CreateService(IOrderSource first, IOrderSource second) =>
        new(first, second, new FixedClock(DateTimeOffset.UnixEpoch));

    private sealed class ControlledSource : IOrderSource
    {
        private readonly TaskCompletionSource<Order[]> completion =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public bool Started { get; private set; }
        public CancellationToken Token { get; private set; }

        public Task<Order[]> ReadAsync(CancellationToken token)
        {
            Started = true;
            Token = token;
            return completion.Task.WaitAsync(token);
        }

        public void Complete(Order[] orders) => completion.TrySetResult(orders);
    }

    private sealed class FailedSource(Exception error) : IOrderSource
    {
        public Task<Order[]> ReadAsync(CancellationToken token) =>
            Task.FromException<Order[]>(error);
    }
}
