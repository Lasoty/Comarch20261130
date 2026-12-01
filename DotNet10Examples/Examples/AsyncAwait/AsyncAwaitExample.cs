namespace DotNet10ExamplesStarter.Examples.AsyncAwait;

internal static class AsyncAwaitExample
{
    private static async Task<int> Double(Task<int> input)
    {
        int value = await input;
        await Task.Delay(3_000);
        Console.WriteLine($"{DateTime.Now} - Wykonano metodę Double.");
        return 2 * value;
    }

    public static async Task Run()
    {
        var task = Double(Task.FromResult(21));
        Console.WriteLine($"{DateTime.Now} - Zakończono: {task.IsCompletedSuccessfully}; Wynik: {await task}.");
    }
}
