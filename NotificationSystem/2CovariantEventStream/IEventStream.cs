namespace NotificationSystem.CovariantEventStream;

// =========================
// 2. Covariant event stream
// =========================

public interface IEventStream< out TEvent>
    where TEvent : DomainEvent
{
    int Count { get; }
    TEvent GetAt(int index);
}

public class InMemoryEventStream<TEvent> : IEventStream<TEvent>
    where TEvent : DomainEvent
{
    private readonly List<TEvent> _events = new();

    public void Add(TEvent e)
    {
        _events.Add(e);
    }
    public int Count => _events.Count;

    public TEvent GetAt(int index) => _events[index];
}