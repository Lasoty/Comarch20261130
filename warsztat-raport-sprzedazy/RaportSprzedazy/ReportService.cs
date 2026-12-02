namespace RaportSprzedazy;

public sealed class ReportService(
    IOrderSource web,
    IOrderSource store,
    TimeProvider clock)
{
    public async Task<SalesReport> GenerateAsync(DateOnly day, CancellationToken token)
    {
        Order[] orders = await LoadOrdersAsync(token);
        token.ThrowIfCancellationRequested();
        RegionRow[] rows = BuildRows(orders, day);

        return new SalesReport(
            day,
            clock.GetUtcNow(),
            rows.Sum(row => row.OrderCount),
            rows.Sum(row => row.Revenue),
            rows);
    }

    public Task<Order[]> LoadOrdersAsync(CancellationToken token)
    {
        // TODO 1: Uruchom web.ReadAsync i store.ReadAsync przed oczekiwaniem.
        // Przekaz token obu zrodlom, uzyj Task.WhenAll i polacz wyniki.
        _ = web;
        _ = store;
        throw new NotImplementedException("TODO 1: pobieranie obu eksportow.");
    }

    public static RegionRow[] BuildRows(IEnumerable<Order> orders, DateOnly day)
    {
        // TODO 2: Filtruj dzien i status, grupuj po regionie, policz liczbe
        // zamowien i przychod. Sortuj po przychodzie malejaco, potem po regionie.
        throw new NotImplementedException("TODO 2: agregacja raportu przez LINQ.");
    }
}
