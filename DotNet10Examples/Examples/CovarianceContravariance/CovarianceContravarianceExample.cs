namespace DotNet10ExamplesStarter.Examples.CovarianceContravariance;

internal static class CovarianceContravarianceExample
{
    internal static IEnumerable<object> Forward(IEnumerable<string> names, Action<object> print)
    {
        IEnumerable<object> objects = names;
        Action<string> printName = print;
        foreach (var name in names) printName(name);
        return objects;
    }

    public static Task Run()
    {
        var objects = Forward(["Anna"], Console.WriteLine);
        Console.WriteLine($"Producent: {objects.Single()}; List<string> → List<object>: " +
            typeof(List<object>).IsAssignableFrom(typeof(List<string>)));
        return Task.CompletedTask;
    }
}
