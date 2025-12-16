namespace NotificationSystem.Generic_pipeline;

// =========================
// 5. Generic pipeline
// =========================

public class EventPipeline<TEvent>
    where TEvent : DomainEvent
{
    private readonly List<Func<TEvent, TEvent>> _steps = new();

    public void AddStep(Func<TEvent, TEvent> step)
    {
        _steps.Add(step);
    }

    public TEvent Process(TEvent e)
    {
        foreach (var step in _steps)
        {
            e = step(e);
        }

        return e;
    }
}