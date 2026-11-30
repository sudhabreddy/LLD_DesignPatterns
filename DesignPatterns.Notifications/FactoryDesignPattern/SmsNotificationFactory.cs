namespace DesignPatterns.FactoryDesignPattern;

internal class SmsNotificationFactory : INotificationFactory
{
    public INotification CreateNotification()
    {
        return new SmsNotification();
    }
}
