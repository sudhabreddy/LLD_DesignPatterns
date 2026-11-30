# Design Patterns

## Factory Method: Notifications

Notifications are created through the Factory Method pattern. Each channel (SMS, Push, WhatsApp) has its own `INotification` implementation and a matching `INotificationFactory`. A `NotificationFactoryRegistry` maps channel names to factories.

### Structure

```
DesignPatterns.slnx
DesignPatterns.Notifications/        class library
  FactoryDesignPattern/
    INotification.cs                 (internal) product interface
    INotificationFactory.cs          (internal) factory interface
    SmsNotification.cs               (internal) concrete product
    SmsNotificationFactory.cs        (internal) concrete factory
    PushNotification.cs              (internal)
    PushNotificationFactory.cs       (internal)
    WhatsAppNotification.cs          (internal)
    WhatsAppNotificationFactory.cs   (internal)
    NotificationFactoryRegistry.cs   (internal) channel name -> factory
  Services/
    NotificationService.cs           (public)   the only entry point for clients
DesignPatterns/                      console app (client)
  Program.cs                         references DesignPatterns.Notifications
```

### Clients use only the service layer

Clients never see the factories or the registry. `NotificationService` builds and owns the registry internally, so a client only does this:

```csharp
using DesignPatterns.Services;

var notificationService = new NotificationService();
notificationService.SendNotification("whatsapp", "Hello, World!");
```

How this works:

- **Public parameterless constructor.** `NotificationService()` registers the default channels (`sms`, `push`, `whatsapp`) in a private `CreateDefaultRegistry()` method.
- **Internal constructor for tests.** `NotificationService(NotificationFactoryRegistry registry)` is `internal`, so tests can supply a custom registry (via `InternalsVisibleTo`) without exposing it to clients.
- **Channel discovery.** `SupportedChannels` lists the available channels without exposing the factories.
- **Everything else is `internal`.** That covers the product and factory interfaces, the concrete classes and the registry.

### Adding a new channel

1. Create `XyzNotification : INotification` (internal).
2. Create `XyzNotificationFactory : INotificationFactory` (internal).
3. Register it in `NotificationService.CreateDefaultRegistry()`:
   ```csharp
   .Register("xyz", new XyzNotificationFactory())
   ```

No client code changes are needed.

### The boundary is enforced by the compiler

The factories live in a separate class library, and `internal` hides types from other assemblies. As a result, the console app can see only `NotificationService`. Any attempt to use a factory from the client fails to build:

```csharp
// In DesignPatterns/Program.cs
var f = new DesignPatterns.FactoryDesignPattern.SmsNotificationFactory();
// error CS0122: 'SmsNotificationFactory' is inaccessible due to its protection level
```

### Build and run

```sh
dotnet build DesignPatterns.slnx
dotnet run --project DesignPatterns
```
