using RaportSprzedazy;

namespace Sprawdzenie;

internal static class Checks
{
    private static readonly DateOnly Day = new(2026, 11, 30);

    internal static async Task<int> RunAsync()
    {
        (string Name, Func<Task> Run)[] checks =
        [
            ("TODO 1: oba odczyty rozpoczete przed oczekiwaniem", StartsBothAsync),
            ("TODO 1: anulowanie dociera do obu zrodel", CancellationAsync),
            ("TODO 1: blad zrodla nie zamienia sie w czesciowy raport", SourceErrorAsync),
            ("TODO 2: filtr, grupowanie, kwoty i kolejnosc", AggregationAsync),
            ("TODO 2: brak pasujacych zamowien", EmptyAsync),
            ("TODO 2: kontrola kwot z prawdziwych plikow XML", XmlAsync),
            ("TODO 3: test uczestnika ze stalym zegarem", ParticipantCheck.FixedClockAsync)
        ];

        int failures = 0;
        foreach (var check in checks)
        {
            try
            {
                await check.Run();
                Console.WriteLine($"OK   {check.Name}");
            }
            catch (Exception ex)
            {
                failures++;
                Console.WriteLine($"BLAD {check.Name}: {ex.Message}");
            }
        }

        Console.WriteLine($"Zaliczone: {checks.Length - failures}/{checks.Length}");
        return failures == 0 ? 0 : 1;
    }

    internal static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static ReportService Service(IOrderSource first, IOrderSource second) =>
        new(first, second, new FixedClock(DateTimeOffset.UnixEpoch));

    private static async Task StartsBothAsync()
    {
        var first = new ControlledSource();
        var second = new ControlledSource();
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        Task<Order[]> pending = Service(first, second).LoadOrdersAsync(stop.Token);
        try
        {
            Require(first.Started && second.Started,
                "Uruchom oba ReadAsync przed pierwszym await; nie uzywaj Task.Run.");
        }
        finally
        {
            first.Complete([new("A", Day, "A", OrderStatus.Paid, [])]);
            second.Complete([new("B", Day, "B", OrderStatus.Paid, [])]);
            await pending.WaitAsync(TimeSpan.FromSeconds(3));
        }

        Order[] result = await pending;
        Require(result.Select(order => order.Id).Order().SequenceEqual(["A", "B"]),
            "Wynik powinien zawierac zamowienia z obu zrodel.");
    }

    private static async Task CancellationAsync()
    {
        using var stop = new CancellationTokenSource();
        var first = new ControlledSource();
        var second = new ControlledSource();
        Task<Order[]> pending = Service(first, second).LoadOrdersAsync(stop.Token);
        stop.Cancel();
        try
        {
            await pending.WaitAsync(TimeSpan.FromSeconds(3));
            throw new InvalidOperationException("Oczekiwano OperationCanceledException.");
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            Require(first.Started && second.Started &&
                    first.Token == stop.Token && second.Token == stop.Token,
                "Oba zrodla musza otrzymac przekazany token.");
        }
        finally
        {
            first.Complete([]);
            second.Complete([]);
        }
    }

    private static async Task SourceErrorAsync()
    {
        var failure = new IOException("Zrodlo niedostepne.");
        try
        {
            await Service(new FailedSource(failure), new MemorySource())
                .GenerateAsync(Day, default);
            throw new InvalidOperationException("Nie wolno zwracac raportu po bledzie odczytu.");
        }
        catch (IOException ex) when (ReferenceEquals(ex, failure))
        {
        }
    }

    private static Task AggregationAsync()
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
        Require(ReportService.BuildRows(orders, Day).SequenceEqual(expected),
            "Oczekiwano B:2:42, A:1:21, C:1:21. Licz zamowienia, nie pozycje ani sztuki.");
        return Task.CompletedTask;
    }

    private static async Task EmptyAsync()
    {
        var service = Service(
            new MemorySource(new Order("1", Day, "X", OrderStatus.Pending, [new(1, 9m)])),
            new MemorySource());
        SalesReport report = await service.GenerateAsync(Day, default);
        Require(report.Regions.Length == 0 && report.OrderCount == 0 && report.Revenue == 0m,
            "Brak pasujacych danych oznacza pusta tablice i zerowe sumy.");
    }

    private static async Task XmlAsync()
    {
        string data = Path.Combine(AppContext.BaseDirectory, "Data");
        var service = Service(
            new XmlOrderSource(Path.Combine(data, "web.xml"), TimeSpan.Zero),
            new XmlOrderSource(Path.Combine(data, "store.xml"), TimeSpan.Zero));
        SalesReport report = await service.GenerateAsync(Day, default);
        RegionRow[] expected =
        [
            new("Polnoc", 2, 400m), new("Poludnie", 2, 400m),
            new("Wschod", 1, 50.50m), new("Zachod", 2, 50.50m)
        ];
        Require(report.Regions.SequenceEqual(expected) &&
                report.OrderCount == 7 && report.Revenue == 901m,
            "Dane XML powinny dac 7 zamowien i 901.00 PLN w czterech regionach.");
    }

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
