using System.Security.AccessControl;

namespace DotNet10ExamplesStarter.Examples.FullJoin;

internal static class FullJoinExample
{
    private static string[] Reconcile(string[] left,  string[] right)
    {
        return left.FullJoin(right, l => l, r => r, (l, r) => $"{l ?? "-"} | {r ?? "-"}").ToArray();
    }

    public static Task Run()
    {

        Console.WriteLine(string.Join("\n", Reconcile(["A", "B"], ["B", "C"])));
        return Task.CompletedTask;
    }
}
