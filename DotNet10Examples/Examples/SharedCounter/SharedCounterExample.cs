namespace DotNet10ExamplesStarter.Examples.SharedCounter;

internal static class SharedCounterExample
{
    public static Task Run()
    {
        Lock gate = new();
        int count = 0;
        Parallel.For(0, 50_000, _ =>
        {
            lock (gate)
            {
                count++;
            }
        });

        Console.WriteLine($"Licznik: {count}.");

        return Task.CompletedTask;
    }
}
