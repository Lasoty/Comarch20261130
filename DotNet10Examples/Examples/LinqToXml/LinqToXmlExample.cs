using System.Xml.Linq;

namespace DotNet10ExamplesStarter.Examples.LinqToXml;

internal static class LinqToXmlExample
{
    public static Task Run()
    {
        var xml = XElement.Parse("""<items><item stock="0">Kubek</item><item stock="5">Notes</item></items>""");

        var names = from item in xml.Elements("item")
                    where (int?)item.Attribute("stock") > 0
                    select item.Value;

        Console.WriteLine(string.Join(", ", names));
        return Task.CompletedTask;
    }
}
