namespace DesignPatterns.FactoryDesignPattern;

internal class PushNotification : INotification
{
    public void Notify(string message)
    {
        Console.WriteLine($"Sending push notification: {message}");
    }
}
