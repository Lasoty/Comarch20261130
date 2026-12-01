namespace DotNet10ExamplesStarter.Examples.DelegatesFuncAction;

internal static class DelegatesFuncActionExample
{
    public static Task Run()
    {
        int First(int n) { Console.WriteLine($"Pierwszy: {n} → {n + 1}"); return n + 1; }
        int Last(int n) { Console.WriteLine($"Drugi: {n} → {2 * n}"); return 2 * n; }

        Func<int, int> handlers = First;
        handlers += Last;
        var result = handlers(10);

        Console.WriteLine($"Wynik ostatniego: {result}");
        return Task.CompletedTask;
    }
}
