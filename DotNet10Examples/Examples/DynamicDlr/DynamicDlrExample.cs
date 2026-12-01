using Microsoft.CSharp.RuntimeBinder;

namespace DotNet10ExamplesStarter.Examples.DynamicDlr;

internal static class DynamicDlrExample
{
    private sealed record Invoice(decimal Net);

    public static Task Run()
    {
        dynamic invoice = new Invoice(100m);
        Console.WriteLine(invoice.Net);
        try { Console.WriteLine(invoice.Gross); }
        catch (RuntimeBinderException)
        { Console.WriteLine("Brak właściwości Gross"); }
        return Task.CompletedTask;
    }
}