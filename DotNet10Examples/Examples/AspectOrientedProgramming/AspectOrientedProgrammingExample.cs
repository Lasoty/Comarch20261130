using System.Diagnostics;
using System.Formats.Cbor;

namespace DotNet10ExamplesStarter.Examples.AspectOrientedProgramming;

internal static class AspectOrientedProgrammingExample
{
    internal sealed record Report(string Title, DateTimeOffset Created);

    internal interface IReports
    {
        Report Create(string Title);
    }

    internal class Reports(TimeProvider clock) : IReports
    {
        public Report Create(string Title)
        {
            return new(Title.Trim(), clock.GetUtcNow());
        }
    }

    internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }

    internal sealed class Logged(IReports inner, Action<string> write) : IReports
    {
        public Report Create(string Title)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Report report = inner.Create(Title);
            stopwatch.Stop();
            write($"Utworzono {report.Title} w czasie {stopwatch.ElapsedMilliseconds} ms");
            return report;
        }
    }

    public static async Task Run()
    {
        var clock = new FixedClock(DateTime.UnixEpoch);
        IReports reports = new Logged(new Reports(clock), Console.WriteLine);

        Report report = reports.Create("  STAN  ");
        Console.WriteLine($"Klient dosta³: {report.Title}");
    }
}
