using RaportSprzedazy;

namespace Sprawdzenie;

internal static class ParticipantCheck
{
    internal static Task FixedClockAsync()
    {
        // TODO 3: Napisz test AAA wedlug ZADANIE.md.
        throw new NotImplementedException("TODO 3: test raportu ze stalym zegarem.");
    }
}

internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

internal sealed class MemorySource(params Order[] orders) : IOrderSource
{
    public Task<Order[]> ReadAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        return Task.FromResult(orders);
    }
}
