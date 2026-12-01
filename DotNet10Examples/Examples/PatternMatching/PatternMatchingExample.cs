using System.Runtime.CompilerServices;

namespace DotNet10ExamplesStarter.Examples.PatternMatching;

internal static class PatternMatchingExample
{
    private sealed record Payment(int Amount, string[] Tags);
    private sealed record Refund(int Amount);
    private union Transaction(Payment, Refund);

    private static string Clasify(Transaction tx)
    {
        string result = tx switch
        {
            Payment { Amount: > 0, Tags: ["VIP", ..] } => "VIP",
            Payment { Amount: > 0 and <= 1000 } => "Wpłata",
            Payment => "Do sprawdzenia",
            Refund => "Zwrot"
        };

        return result;
    }

    public static async Task Run()
    {
        Transaction[] entries = [
            new Payment(25, ["VIP"]),
            new Payment(0, []),
            new Refund(11),
            ];


        foreach (var entry in entries)
        {
            string clasify = Clasify(entry);
            Console.WriteLine(clasify);

            if (entry is Refund { Amount: > 10 })
            {
                Console.WriteLine("Zwrot większy od 10.");
            }

        }

    }
}
