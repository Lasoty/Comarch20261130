namespace DotNet10ExamplesStarter.Examples.EventBroker;

internal static class EventBrokerExample
{
    private sealed class Broker
    {
        public event Action<int>? Ordered;
        public void Publish(int id) => Ordered?.Invoke(id);
    }

    public static Task Run()
    {
        var broker = new Broker();
        Action<int> Stock = delegate (int id) { Console.WriteLine($"Magazyn {id}"); };
        Action<int> Mail = id => Console.WriteLine($"E-mail {id}");

        broker.Ordered += Stock;
        broker.Ordered += Mail;
        broker.Publish(42);
        broker.Ordered -= Mail;
        broker.Publish(43);
        return Task.CompletedTask;
    }
}
