using NotificationSystem.ContravariantDelegate;
using NotificationSystem.CovariantEventStream;
using NotificationSystem.Generic_pipeline;
using NotificationSystem.InvariantNotificationChannels;

internal class Program
{
    private static void Main(string[] args)
    {
        // Create event streams
        var userStream = new InMemoryEventStream<UserRegisteredEvent>();
        var placedStream = new InMemoryEventStream<OrderPlacedEvent>();
        var cancelledStream = new InMemoryEventStream<OrderCancelledEvent>();

        // Add events
        userStream.Add(new UserRegisteredEvent { UserId = "u1", Email = "User1@Example.com " });
        userStream.Add(new UserRegisteredEvent { UserId = "u2", Email = "blocked@mail.com" });

        placedStream.Add(new OrderPlacedEvent { OrderId = "o1", TotalAmount = 150, Email = "qarakusi@gmai.com"});
        placedStream.Add(new OrderPlacedEvent { OrderId = "o2", TotalAmount = 50, Email = "erkanyuni@gmail.com"});

        cancelledStream.Add(new OrderCancelledEvent { OrderId = "o3", Reason = "Customer request" });

        // Covariance
        IEventStream<DomainEvent> domainUsers = userStream;
        IEventStream<DomainEvent> domainPlaced = placedStream;
        IEventStream<DomainEvent> domainCancelled = cancelledStream;

        var dispatcher = new NotificationDispatcher();

        // Subscribe to general event
        dispatcher.OnAnyEvent += e =>
            Console.WriteLine($"[ANY] Received {e.GetType().Name}");

        // Contravariant handlers
        void HandleAny(DomainEvent e) =>
            Console.WriteLine($"[CONTRA] Handled {e.GetType().Name}");
        
        dispatcher.OnUserRegistered += HandleAny;
        dispatcher.OnOrderPlaced += HandleAny;
        dispatcher.OnOrderCancelled += HandleAny;
        
        // Filters with closures
        decimal minOrderAmount = 100;
        string blockedEmail = "blocked@mail.com";
        dispatcher.SetFilter(e =>
        {
            return e switch
            {
                UserRegisteredEvent u => u.Email.Trim().ToLower() != blockedEmail,
                OrderPlacedEvent op => op.TotalAmount >= minOrderAmount,
                _ => true
            };
        });

        // Pipelines
        var userPipeline = new EventPipeline<UserRegisteredEvent>();
        userPipeline.AddStep(e =>
        {
            Console.WriteLine($"[PIPELINE] Normalizing email for {e.UserId}");
            e.Email = e.Email.Trim().ToLower();
            return e;
        });
        
 
        var placedPipeline = new EventPipeline<OrderPlacedEvent>();
        placedPipeline.AddStep(e =>
        {
            Console.WriteLine($"[PIPELINE] Checking discount for order {e.OrderId}");
            if (e.TotalAmount > 200)
                e.TotalAmount -= 20;
            return e;
        });

        var cancelledPipeline = new EventPipeline<OrderCancelledEvent>();
        cancelledPipeline.AddStep(e =>
        {
            Console.WriteLine($"[PIPELINE] Sanitizing cancel reason for {e.OrderId}");
            e.Reason = e.Reason.Trim();
            return e;
        });

        // Notification channels
        var emailUser = new EmailNotificationChannel<UserRegisteredEvent>();
        var logUser = new LogNotificationChannel<UserRegisteredEvent>();

        var emailPlaced = new EmailNotificationChannel<OrderPlacedEvent>();
        var logPlaced = new LogNotificationChannel<OrderPlacedEvent>();

        var emailCancelled = new EmailNotificationChannel<OrderCancelledEvent>();
        var logCancelled = new LogNotificationChannel<OrderCancelledEvent>();

        dispatcher.OnUserRegistered += e => emailUser.Send(e);
        dispatcher.OnUserRegistered += e => logUser.Send(e);

        dispatcher.OnOrderPlaced += e => emailPlaced.Send(e);
        dispatcher.OnOrderPlaced += e => logPlaced.Send(e);

        dispatcher.OnOrderCancelled += e => emailCancelled.Send(e);
        dispatcher.OnOrderCancelled += e => logCancelled.Send(e);

        // Dispatch all events
        Console.WriteLine("=== Dispatching UserRegisteredEvent ===");
        DispatchStream(domainUsers, dispatcher, userPipeline);

        Console.WriteLine("=== Dispatching OrderPlacedEvent ===");
        DispatchStream(domainPlaced, dispatcher, placedPipeline);

        Console.WriteLine("=== Dispatching OrderCancelledEvent ===");
        DispatchStream(domainCancelled, dispatcher, cancelledPipeline);

        Console.WriteLine("=== Done ===");
    }
    

    private static void DispatchStream<TEvent>(
        IEventStream<DomainEvent> stream,
        NotificationDispatcher dispatcher,
        EventPipeline<TEvent> pipeline)
        where TEvent : DomainEvent
    {
        for (int i = 0; i < stream.Count; i++)
        {
            var e = stream.GetAt(i);

            if (e is TEvent typed)
            {
                e = pipeline.Process(typed);
            }

            dispatcher.Dispatch(e);
        }
    }
}