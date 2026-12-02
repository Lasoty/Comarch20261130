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

    public async Task<Order[]> LoadOrdersAsync(CancellationToken token)
    {
        Task<Order[]> webOrders = web.ReadAsync(token);
        Task<Order[]> storeOrders = store.ReadAsync(token);
        Order[][] batches = await Task.WhenAll(webOrders, storeOrders);
        return batches.SelectMany(batch => batch).ToArray();
    }

    public static RegionRow[] BuildRows(IEnumerable<Order> orders, DateOnly day)
    {
        return orders
            .Where(order => order.Day == day &&
                            order.Status is OrderStatus.Paid or OrderStatus.Shipped)
            .GroupBy(order => order.Region)
            .Select(group => new RegionRow(
                group.Key,
                group.Count(),
                group.Sum(order => order.Lines.Sum(line => line.Quantity * line.UnitPrice))))
            .OrderByDescending(row => row.Revenue)
            .ThenBy(row => row.Region, StringComparer.Ordinal)
            .ToArray();
    }
}
