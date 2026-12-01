namespace DotNet10ExamplesStarter.Examples.UnionPatterns;

internal static class UnionPatternsExample
{
    private sealed record Payment(int Amount, string[] Tags);
    private sealed record Refund(int Amount);
    private union Transaction(Payment, Refund);

    internal closed record State;
    internal sealed record Accepted : State;
    internal sealed record Rejected : State;

    internal static string Status<T>(T state) where T : State
    {
        string status = state switch
        {
            Accepted => "przyjęta",
            Rejected => "odrzucona"
        };

        return status;
    }



    public static async Task Run()
    {
        Console.WriteLine(Status(new Accepted()));
        Console.WriteLine(Status(new Rejected()));
        // Console.WriteLine(Status(new Payment(10, [])));
    }
}
