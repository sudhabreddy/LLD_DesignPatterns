namespace DesignPatterns.FactoryDesignPattern;

internal class WhatsAppNotificationFactory : INotificationFactory
{
    public INotification CreateNotification()
    {
        return new WhatsAppNotification();
    }
}
