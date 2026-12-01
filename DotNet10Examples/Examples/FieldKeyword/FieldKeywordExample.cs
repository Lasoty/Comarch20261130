namespace DotNet10ExamplesStarter.Examples.FieldKeyword;

internal static class FieldKeywordExample
{
    internal sealed class Item
    {
        public required string Name
        {
            get;
            init => field = !string.IsNullOrWhiteSpace(value)
                ? value.Trim() : throw new ArgumentException();

        }
    }

    public static Task Run()
    {
        var current = new Item {Name = "  Notes  " };
        Console.WriteLine($"{current.Name}");


        try
        {
            current = new Item { Name = "  " };
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Odrzucono pustą nazwę, current.Name = {current.Name}.");
        }

        return Task.CompletedTask;
    }
}
