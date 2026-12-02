namespace RaportSprzedazy;

public enum OrderStatus { Pending, Paid, Shipped, Cancelled }

public sealed record OrderLine(int Quantity, decimal UnitPrice);

public sealed record Order(
    string Id,
    DateOnly Day,
    string Region,
    OrderStatus Status,
    OrderLine[] Lines);

public sealed record RegionRow(string Region, int OrderCount, decimal Revenue);

public sealed record SalesReport(
    DateOnly Day,
    DateTimeOffset GeneratedAtUtc,
    int OrderCount,
    decimal Revenue,
    RegionRow[] Regions);

public interface IOrderSource
{
    Task<Order[]> ReadAsync(CancellationToken token);
}
