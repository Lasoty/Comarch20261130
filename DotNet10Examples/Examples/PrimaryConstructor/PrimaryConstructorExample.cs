using System;
using System.Collections.Generic;
using System.Text;

namespace DotNet10ExamplesStarter.Examples.PrimaryConstructor;

public static class PrimaryConstructorExample
{
    internal class FixedClock(DateTimeOffset dateTime)
    {
        public DateTimeOffset DateTime { get; } = dateTime;
    }

    internal record ReportItem(int Id, string Name, DateTimeOffset CreatedAt);


    internal static async Task Run()
    {
        var clock = new FixedClock(DateTime.UtcNow);
        var record = new ReportItem(1, "Raport", clock.DateTime);
        var record2 = record;
        

        Console.WriteLine($"Dzisiejszy raport: {record}");
    }
}
