using DotNet10ExamplesStarter.Examples.AspectOrientedProgramming;
using DotNet10ExamplesStarter.Examples.AsyncAwait;
using DotNet10ExamplesStarter.Examples.AsyncPatterns;
using DotNet10ExamplesStarter.Examples.AsyncStreams;
using DotNet10ExamplesStarter.Examples.CollectionArguments;
using DotNet10ExamplesStarter.Examples.ConcurrentProgramming;
using DotNet10ExamplesStarter.Examples.ConditionalAssignment;
using DotNet10ExamplesStarter.Examples.CovarianceContravariance;
using DotNet10ExamplesStarter.Examples.DelegatesFuncAction;
using DotNet10ExamplesStarter.Examples.DependencyInjection;
using DotNet10ExamplesStarter.Examples.DistributedCommunication;
using DotNet10ExamplesStarter.Examples.DynamicDlr;
using DotNet10ExamplesStarter.Examples.EventBroker;
using DotNet10ExamplesStarter.Examples.ExtensionMethods;
using DotNet10ExamplesStarter.Examples.FieldKeyword;
using DotNet10ExamplesStarter.Examples.FullJoin;
using DotNet10ExamplesStarter.Examples.GenericTypes;
using DotNet10ExamplesStarter.Examples.Iterators;
using DotNet10ExamplesStarter.Examples.JsonLines;
using DotNet10ExamplesStarter.Examples.LabeledLoops;
using DotNet10ExamplesStarter.Examples.LambdaClosuresExpressionTrees;
using DotNet10ExamplesStarter.Examples.LinqRelationalXml;
using DotNet10ExamplesStarter.Examples.LinqToXml;
using DotNet10ExamplesStarter.Examples.NamedOptionalArguments;
using DotNet10ExamplesStarter.Examples.ObjectAndCollectionInitializers;
using DotNet10ExamplesStarter.Examples.PartialClassesMethods;
using DotNet10ExamplesStarter.Examples.PatternMatching;
using DotNet10ExamplesStarter.Examples.PrimaryConstructor;
using DotNet10ExamplesStarter.Examples.Ranges;
using DotNet10ExamplesStarter.Examples.ReflectionAttributes;
using DotNet10ExamplesStarter.Examples.SharedCounter;
using DotNet10ExamplesStarter.Examples.SpanParameters;
using DotNet10ExamplesStarter.Examples.T4Templates;
using DotNet10ExamplesStarter.Examples.UnionPatterns;
using DotNet10ExamplesStarter.Examples.UnitTestsAaa;

namespace DotNet10ExamplesStarter;

internal static class Program
{
    // Kolejność jak w programie szkolenia. F12 na Run otwiera plik ćwiczenia.
    private static readonly Exercise[] Exercises =
    [
        // Dzień 1
        new(1, "delegaty", "multicast", "Kolejność i wynik delegata multicast", DelegatesFuncActionExample.Run),
        new(2, "delegaty", "odbiorcy-zamowienia", "Odbiorcy zdarzenia zamówienia", EventBrokerExample.Run),
        new(3, "metadane", "opis-wtyczki", "Opis wtyczki z atrybutu", ReflectionAttributesExample.Run),
        new(4, "generyki", "zamiana-wartosci", "Zamiana wartości przez ref", GenericTypesExample.Run),
        new(5, "generyki", "producent-konsument", "Wariancja producenta i konsumenta", CovarianceContravarianceExample.Run),
        new(6, "iteratory", "licznik-pobran", "Licznik pobrań iteratora", IteratorsExample.Run),
        new(7, "generowanie", "szablon-flagi", "Transformacja szablonu T4", T4TemplatesExample.Run),
        new(8, "generowanie", "generowany-regex", "Generowane wyrażenie regularne", PartialClassesMethodsExample.Run),
        new(9, "inicjalizacja", "kolekcja-z-rozwinieciem", "Wyrażenie kolekcji z rozwinięciem", ObjectAndCollectionInitializersExample.Run),
        new(10, "inicjalizacja", "stan-wlasciwosci", "Właściwość z init, required i field", FieldKeywordExample.Run),
        new(11, "inicjalizacja", "warunkowe-przypisanie", "Warunkowe przypisanie", ConditionalAssignmentExample.Run),
        new(12, "inicjalizacja", "argumenty-kolekcji", "Argumenty wyrażenia kolekcji", CollectionArgumentsExample.Run),

        // Dzień 2
        new(13, "rozszerzenia", "rozszerzenie-tekstu", "Blok extension dla tekstu", ExtensionMethodsExample.Run),
        new(14, "linq", "predykat-i-drzewo", "Predykat a drzewo wyrażeń", LambdaClosuresExpressionTreesExample.Run),
        new(15, "linq", "projekcja-sqlite", "Projekcja zapytania do SQLite", LinqRelationalXmlExample.Run),
        new(16, "linq", "zapytanie-xml", "Zapytanie LINQ to XML", LinqToXmlExample.Run),
        new(17, "linq", "pelne-zlaczenie", "Pełne złączenie sekwencji", FullJoinExample.Run),
        new(18, "wywolania", "kontrakt-wywolania", "Argument pominięty a null", NamedOptionalArgumentsExample.Run),
        new(19, "wywolania", "dynamiczna-faktura", "Późne wiązanie faktury", DynamicDlrExample.Run),
        new(20, "rownoleglosc", "agregacja-plinq", "Agregacja sekwencyjna i PLINQ", ConcurrentProgrammingExample.Run),
        new(21, "rownoleglosc", "wspolny-licznik", "Wspólny licznik z Lock", SharedCounterExample.Run),
        new(22, "asynchronicznosc", "gotowy-wynik", "Gotowy wynik a zawieszenie", AsyncAwaitExample.Run),
        new(23, "asynchronicznosc", "kompozycja-i-anulowanie", "Kompozycja zadań i anulowanie", AsyncPatternsExample.Run),

        // Dzień 3
        new(24, "wzorce", "klasyfikacja-transakcji", "Klasyfikacja transakcji wzorcami", PatternMatchingExample.Run),
        new(25, "wzorce", "kompletnosc-wzorcow", "Kompletność wzorców unii i hierarchii", UnionPatternsExample.Run),
        new(26, "zakresy", "kopia-i-widok", "Kopia tablicy a widok Span", RangesExample.Run),
        new(27, "zakresy", "suma-wycinka", "Suma wycinka przez params ReadOnlySpan", SpanParametersExample.Run),
        new(28, "strumienie", "przerwany-strumien", "Anulowanie strumienia asynchronicznego", AsyncStreamsExample.Run),
        new(29, "strumienie", "strumien-jsonl", "Tablica JSON a JSON Lines", JsonLinesExample.Run),
        new(30, "sterowanie-petlami", "skanowanie-wierszy", "Skanowanie wierszy z etykietami", LabeledLoopsExample.Run),
        new(31, "http", "zamowienie-http", "Pobranie zamówienia przez HTTP", DistributedCommunicationExample.Run),
        new(32, "zaleznosci", "zegar-i-konstruktor", "Zegar jako jawna zależność", DependencyInjectionExample.Run),
        new(33, "zaleznosci", "dekorator-uslugi", "Dekorator logujący usługę", AspectOrientedProgrammingExample.Run),
        new(34, "testowanie", "raport-ze-stalym-czasem", "Raport ze stałym czasem w teście AAA", UnitTestsAaaExample.Run),
        new(35, "jezyk-csharp", "primary-constructor", "Konstruktor podstawowy", PrimaryConstructorExample.Run),

    ];

    private static async Task<int> Main(string[] args)
    {
        if (args is ["--list"])
        {
            foreach (var item in Exercises)
                Console.WriteLine($"{item.TopicId}\t{item.DemoId}\t{item.Run.Method.DeclaringType!.Name}.{item.Run.Method.Name}\t{item.Title}");
            return 0;
        }

        if (args is ["--demo", var id])
        {
            var chosen = Array.Find(Exercises, item => item.DemoId == id);
            if (chosen is not null)
            {
                await chosen.Run();
                return 0;
            }
            Console.Error.WriteLine($"Nieznany identyfikator ćwiczenia: {id}");
            return 1;
        }

        if (args.Length != 0)
        {
            Console.Error.WriteLine("Użycie: bez argumentów (menu), --list lub --demo <demoId>.");
            return 1;
        }

        while (true)
        {
            Console.WriteLine("Ćwiczenia C# 15 / .NET 11");
            string? previousTopic = null;
            foreach (var item in Exercises)
            {
                if (item.TopicId != previousTopic)
                    Console.WriteLine($"\n[{item.TopicId}]");
                previousTopic = item.TopicId;
                Console.WriteLine($"{item.Number,2}. {item.Title} ({item.DemoId})");
            }
            Console.Write("\nWybierz numer lub demoId (0 – wyjście): ");
            var input = Console.ReadLine()?.Trim();
            if (input is null or "0")
                return 0;

            var selected = Array.Find(Exercises, item => item.DemoId == input || item.Number.ToString() == input);
            if (selected is null)
            {
                Console.WriteLine("Nieprawidłowy wybór.");
                continue;
            }

            Console.WriteLine($"\n{selected.Number}. {selected.Title} → {selected.Run.Method.DeclaringType!.Name}.{selected.Run.Method.Name}");
            Console.Clear();
            await selected.Run();
            Console.WriteLine();
            if (!Console.IsInputRedirected)
            {
                Console.Write("Naciśnij Enter, aby wrócić do menu...");
                if (Console.ReadLine() is null)
                    return 0;
            }
        }
    }
}

internal sealed record Exercise(int Number, string TopicId, string DemoId, string Title, Func<Task> Run);