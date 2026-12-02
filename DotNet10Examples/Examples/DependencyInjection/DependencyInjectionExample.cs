using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace DotNet10ExamplesStarter.Examples.DependencyInjection;

internal static class DependencyInjectionExample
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

    internal sealed class ExampleRun(IReports reports)
    {
        public void Run()
        {
            Report report = reports.Create("  STAN  ");
            Console.WriteLine($"Klient dosta³: {report.Title}");
        }
    }

    public static async Task Run()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<TimeProvider, FixedClock>(sp => new FixedClock(DateTimeOffset.UnixEpoch));
        services.AddTransient<IReports>(sp => 
        {
            var reports = new Reports(sp.GetRequiredService<TimeProvider>());
            return new Logged(reports, Console.WriteLine);
        });
        services.AddTransient<ExampleRun>();

        var sp = services.BuildServiceProvider();
        var exampleRun = sp.GetRequiredService<ExampleRun>();
        exampleRun.Run();
    }
}

