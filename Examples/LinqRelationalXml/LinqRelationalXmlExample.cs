using DotNet10ExamplesStarter.Examples.GenericTypes;
using System.Xml.Linq;

namespace DotNet10ExamplesStarter.Examples.LinqRelationalXml;

internal static class LinqRelationalXmlExample
{
    public static void Run()
    {
        string[] words = ["jeden", "dwa", "trzy", "cztery", "pięć"];

        var methodSyntax = words
            .Where(x => x.Length > 5)
            .OrderBy(x => x)
            .Select(x => x.ToUpper());

        var querySyntax = from w in words
                          where w.Length > 5
                          orderby w 
                          select w.ToLower();

        XElement xml = new("Person",
            new XAttribute("CanCode", true),
            new XElement("Name", "Leszek Lewandowski"),
            new XElement("Age", 40)
            );

        var people = new[]
        {
            new Person("Ala", 25, true),
            new Person("Ola", 17, false)
        };

        var adultsWhoCode = people.Where(p => p.Age >= 18 && p.CanCode).ToList();

        Console.WriteLine(string.Join(", ", methodSyntax));
        Console.WriteLine(string.Join(", ", querySyntax));
        Console.WriteLine(xml.Element("Name")?.Value);
        Console.WriteLine(adultsWhoCode.Single().Name);

        Console.WriteLine($"people[0]: {people[0].GetHashCode()}, adultsWhoCode[0]: {adultsWhoCode[0].GetHashCode()}");
    }
}
