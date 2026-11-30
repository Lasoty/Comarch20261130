namespace DotNet10ExamplesStarter.Examples.DelegatesFuncAction;

internal static class DelegatesFuncActionExample
{
    public static void Run()
    {
        PriceRule rule = AddVat;
        rule += AddServiceFee;
        
        Console.WriteLine($"Multicast zwraca wynik ostatniej metody: {rule(100):0.00}");
    }

    private delegate decimal PriceRule(decimal net);
    
    private static decimal AddVat(decimal net) => net * 1.23m;
    private static decimal AddServiceFee(decimal net) => net + 10m;
}
