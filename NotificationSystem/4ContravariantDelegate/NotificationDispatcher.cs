namespace NotificationSystem.ContravariantDelegate;

// =========================
// 4. Contravariant delegate + events
// =========================

public delegate void EventCallback<in TEvent>(TEvent e)
    where TEvent : DomainEvent;

public class NotificationDispatcher
{
    // Event for all domain events
    public event EventCallback<DomainEvent> OnAnyEvent;

    // Event for a specific event type
    public event EventCallback<UserRegisteredEvent> OnUserRegistered;
    public event EventCallback<OrderPlacedEvent> OnOrderPlaced;
    public event EventCallback<OrderCancelledEvent> OnOrderCancelled;
    // Filter using Predicate<T> (closure support)
    private Predicate<DomainEvent> _filter = e => true;

    public void SetFilter(Predicate<DomainEvent> filter)
    { 
        _filter = filter ?? (_ => true);
    }
    
    public void Dispatch(DomainEvent e)
    {
        if (!_filter(e))
            return;

        OnAnyEvent?.Invoke(e);
        
        switch (e)
        {
            case UserRegisteredEvent u:
                OnUserRegistered?.Invoke(u);
                break;

            case OrderPlacedEvent op:
                OnOrderPlaced?.Invoke(op);
                break;

            case OrderCancelledEvent oc:
                OnOrderCancelled?.Invoke(oc);
                break;
        }
    }
}
