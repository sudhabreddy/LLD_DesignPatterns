using DesignPatterns.FactoryDesignPattern;

namespace DesignPatterns.Services;

public class NotificationService
{
    private readonly NotificationFactoryRegistry _registry;

    // Clients only see this constructor; factory wiring is an internal detail.
    public NotificationService()
        : this(CreateDefaultRegistry())
    {
    }

    // Kept internal so tests (via InternalsVisibleTo) can supply a custom registry.
    internal NotificationService(NotificationFactoryRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _registry = registry;
    }

    public IReadOnlyCollection<string> SupportedChannels => _registry.Channels;

    public void SendNotification(string channel, string message)
    {
        var notification = _registry.GetFactory(channel).CreateNotification();
        notification.Notify(message);
    }

    private static NotificationFactoryRegistry CreateDefaultRegistry() =>
        new NotificationFactoryRegistry()
            .Register(NotificationChannels.Sms, new SmsNotificationFactory())
            .Register(NotificationChannels.Push, new PushNotificationFactory())
            .Register(NotificationChannels.WhatsApp, new WhatsAppNotificationFactory());
}
