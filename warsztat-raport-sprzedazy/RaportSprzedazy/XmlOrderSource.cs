using System.Globalization;
using System.Xml.Linq;

namespace RaportSprzedazy;

public sealed class XmlOrderSource(string path, TimeSpan latency) : IOrderSource
{
    public async Task<Order[]> ReadAsync(CancellationToken token)
    {
        await Task.Delay(latency, token);
        await using var stream = File.OpenRead(path);
        XDocument document = await XDocument.LoadAsync(stream, LoadOptions.None, token);
        XElement root = document.Root
            ?? throw new InvalidDataException($"Brak korzenia XML: {path}");

        return root.Elements("order")
            .Select(order => new Order(
                Required(order, "id"),
                DateOnly.ParseExact(Required(order, "day"), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Required(order, "region"),
                Enum.Parse<OrderStatus>(Required(order, "status")),
                order.Elements("line")
                    .Select(line => new OrderLine(
                        int.Parse(Required(line, "quantity"), CultureInfo.InvariantCulture),
                        decimal.Parse(Required(line, "unitPrice"), CultureInfo.InvariantCulture)))
                    .ToArray()))
            .ToArray();
    }

    private static string Required(XElement element, string name) =>
        (string?)element.Attribute(name)
        ?? throw new InvalidDataException($"Brak atrybutu {name} w {element.Name}.");
}
