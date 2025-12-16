// =========================
// 1. Domain events
// =========================

public abstract class DomainEvent
{
    public DateTime OccurredAt { get; }

    public DomainEvent()
    {
        OccurredAt = DateTime.UtcNow; 
    }
}

public interface IEmailEvent
{
    string Email { get; }
}

public class UserRegisteredEvent : DomainEvent, IEmailEvent
{
    public string UserId { get; set; }
    public string Email { get; set; }
}

public class OrderPlacedEvent : DomainEvent,IEmailEvent
{
    public string OrderId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Email { get; set; }
}

public class OrderCancelledEvent : DomainEvent
{
    public string OrderId { get; set; }
    public string Reason { get; set; }
}