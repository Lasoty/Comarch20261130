using System.Linq.Expressions;

namespace DotNet10ExamplesStarter.Examples.LambdaClosuresExpressionTrees;

internal static class LambdaClosuresExpressionTreesExample
{
    public static Task Run()
    {
        int limit = 2;
        Func<int, bool> accepts = n => n > limit;
        Expression<Func<int, bool>> tree = n => n > limit;
        limit = 4;

        Console.WriteLine($"Drzewo: {tree.Body.NodeType}; dla 3: {accepts(3)}, {tree.Compile()(3)}");

        object[] prices = [3, "brak", 7];
        var projection = prices.OfType<int>().Where(accepts).Select(price => new { Price = price });
        foreach (var row in projection) Console.WriteLine(row);
        return Task.CompletedTask;
    }
}
