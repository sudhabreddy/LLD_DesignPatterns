namespace DesignPatterns.FactoryDesignPattern;

internal class PushNotificationFactory : INotificationFactory
{
    public INotification CreateNotification()
    {
        return new PushNotification();
    }
}
