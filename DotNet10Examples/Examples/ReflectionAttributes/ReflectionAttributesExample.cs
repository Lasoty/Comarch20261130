using System.Reflection;

namespace DotNet10ExamplesStarter.Examples.ReflectionAttributes;

internal static class ReflectionAttributesExample
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    private sealed class PluginAttribute(string name) : Attribute
    {
        public string Name { get; } = name;
    }

    [Plugin("Export")]
    private sealed class PluginExample
    {
        public string Run() => "Zapisano";
        public string Fail() => throw new InvalidOperationException("Brak miejsca");
    }
        

    public static Task Run()
    {
        Type type = typeof(PluginExample);

        // typeof(Program).Assembly.GetTypes().Where(t => t.GetCustomAttribute<PluginAttribute>() != null)

        PluginAttribute? label = type.GetCustomAttribute<PluginAttribute>();
        MethodInfo? method = type.GetMethod("Run");

        Console.WriteLine(label?.Name);
        Console.WriteLine(method?.Invoke(new PluginExample(), null));

        Console.WriteLine(type.GetMethod("Uknown") is null ? "Brak metody Uknown" : "Metoda Uknown istnieje");

        try
        {
            type.GetMethod(nameof(PluginExample.Fail))!.Invoke(new PluginExample(), null);
        }
        catch (TargetInvocationException ex)
        {
            Console.WriteLine($"Błąd metody: {ex.InnerException?.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Nieoczekiwany wyjątek: {ex.Message}");
        }

        return Task.CompletedTask;
    }
}
