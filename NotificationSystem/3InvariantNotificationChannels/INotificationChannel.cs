namespace NotificationSystem.InvariantNotificationChannels;

// =========================
// 3. Invariant notification channels
// =========================

public interface INotificationChannel<TEvent>
    where TEvent : DomainEvent
{
    void Send(TEvent e);
}

public class EmailNotificationChannel<TEvent> : INotificationChannel<TEvent>
    where TEvent : DomainEvent
{
    public void Send(TEvent e)
    {
        if (e is IEmailEvent emailEvent)
        {
            Console.WriteLine($"[EMAIL] Sending email to {emailEvent.Email}");
        }
        else
        {
            Console.WriteLine($"[EMAIL] Event {typeof(TEvent).Name} has no email address");
        }
    }
}

public class LogNotificationChannel<TEvent> : INotificationChannel<TEvent>
    where TEvent : DomainEvent
{
    public void Send(TEvent e)
    {
        Console.WriteLine($"[LOG] Logged {typeof(TEvent).Name} at {e.OccurredAt}");
    }
}