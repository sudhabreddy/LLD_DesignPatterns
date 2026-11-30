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
    NotificationChannels.cs          (public)   constants for built-in channel names
    UnsupportedNotificationChannelException.cs  (public) thrown for unknown channels
DesignPatterns/                      console app (client)
  Program.cs                         references DesignPatterns.Notifications
```

### Clients use only the service layer

Clients never see the factories or the registry. `NotificationService` builds and owns the registry internally, so a client only does this:

```csharp
using DesignPatterns.Services;

var notificationService = new NotificationService();
notificationService.SendNotification(NotificationChannels.WhatsApp, "Hello, World!");
```

Use the `NotificationChannels` constants (`Sms`, `Push`, `WhatsApp`) instead of raw strings. You get IntelliSense, and a typo becomes a compile error instead of a runtime exception. Plain strings still work, for example for channel names that come from user input or config.

How this works:

- **Public parameterless constructor.** `NotificationService()` registers the default channels (`sms`, `push`, `whatsapp`) in a private `CreateDefaultRegistry()` method.
- **Internal constructor for tests.** `NotificationService(NotificationFactoryRegistry registry)` is `internal`, so tests can supply a custom registry (via `InternalsVisibleTo`) without exposing it to clients.
- **Channel discovery.** `SupportedChannels` lists the available channels without exposing the factories.
- **Everything else is `internal`.** That covers the product and factory interfaces, the concrete classes and the registry.

### Unknown channels

If you request a channel that isn't registered, `SendNotification` throws `UnsupportedNotificationChannelException`. It's public, so clients can catch it, and it derives from `ArgumentException`. It exposes the requested `Channel` and the registered `SupportedChannels`:

```csharp
try
{
    notificationService.SendNotification("email", "Hello!");
}
catch (UnsupportedNotificationChannelException ex)
{
    Console.WriteLine(ex.Message);
    // Notification channel 'email' is not supported. Supported channels: sms, push, whatsapp. (Parameter 'channel')
}
```

Channel names are case-insensitive. A null, empty or whitespace channel throws `ArgumentException` (or `ArgumentNullException` for null).

### Adding a new channel

1. Create `XyzNotification : INotification` (internal).
2. Create `XyzNotificationFactory : INotificationFactory` (internal).
3. Add a constant to `NotificationChannels`:
   ```csharp
   public const string Xyz = "xyz";
   ```
4. Register it in `NotificationService.CreateDefaultRegistry()`:
   ```csharp
   .Register(NotificationChannels.Xyz, new XyzNotificationFactory())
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
