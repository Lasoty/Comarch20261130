using System.Text.Json;
using RaportSprzedazy;

if (args.Length > 1 || (args.Length == 1 && args[0] != "--cancel"))
{
    Console.Error.WriteLine("Uzycie: dotnet run --project .\\RaportSprzedazy [-- --cancel]");
    return 2;
}

using var stop = new CancellationTokenSource();
ConsoleCancelEventHandler onCancel = (_, e) =>
{
    e.Cancel = true;
    stop.Cancel();
};
Console.CancelKeyPress += onCancel;

try
{
    if (args.Contains("--cancel"))
        stop.CancelAfter(TimeSpan.FromMilliseconds(100));

    string data = Path.Combine(AppContext.BaseDirectory, "Data");
    var service = new ReportService(
        new XmlOrderSource(Path.Combine(data, "web.xml"), TimeSpan.FromMilliseconds(500)),
        new XmlOrderSource(Path.Combine(data, "store.xml"), TimeSpan.FromMilliseconds(500)),
        TimeProvider.System);

    SalesReport report = await service.GenerateAsync(new DateOnly(2026, 11, 30), stop.Token);
    string output = Path.Combine(Environment.CurrentDirectory, "output");
    Directory.CreateDirectory(output);
    string target = Path.Combine(output, "raport.json");
    string temporary = target + ".tmp";
    try
    {
        await File.WriteAllTextAsync(
            temporary,
            JsonSerializer.Serialize(report, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }),
            stop.Token);
        stop.Token.ThrowIfCancellationRequested();
        File.Move(temporary, target, overwrite: true);
    }
    finally
    {
        if (File.Exists(temporary))
            File.Delete(temporary);
    }

    Console.WriteLine($"Raport za {report.Day:yyyy-MM-dd}");
    foreach (RegionRow row in report.Regions)
        Console.WriteLine(FormattableString.Invariant(
            $"{row.Region,-10} | {row.OrderCount} | {row.Revenue:F2} PLN"));
    Console.WriteLine(FormattableString.Invariant(
        $"RAZEM      | {report.OrderCount} | {report.Revenue:F2} PLN"));
    Console.WriteLine($"Zapisano: {target}");
    return 0;
}
catch (NotImplementedException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    Console.Error.WriteLine("Anulowano. Nie zapisano nowego raportu.");
    return 2;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                         or System.Xml.XmlException or FormatException or InvalidDataException)
{
    Console.Error.WriteLine($"Blad raportu: {ex.Message}");
    return 1;
}
finally
{
    Console.CancelKeyPress -= onCancel;
}
