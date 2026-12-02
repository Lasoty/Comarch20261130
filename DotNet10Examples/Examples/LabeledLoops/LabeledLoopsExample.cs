namespace DotNet10ExamplesStarter.Examples.LabeledLoops;

internal static class LabeledLoopsExample
{
    public static async Task Run()
    {
        int[][] rows = [[1, 0, 9], [2, -1, 8], [3]];
        List<int> visited = [];

    outer: foreach (var row in rows)
        {
            foreach (var cell in row)
            {
                if (cell == 0) continue outer;
                if (cell < 0) break outer;
                visited.Add(cell);
            }
        }

        Console.WriteLine(string.Join(", ", visited));
    }
}
