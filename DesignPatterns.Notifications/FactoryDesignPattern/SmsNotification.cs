namespace DesignPatterns.FactoryDesignPattern;

internal class SmsNotification : INotification
{
    public void Notify(string message)
    {
        Console.WriteLine($"Sending SMS notification: {message}");
    }
}
