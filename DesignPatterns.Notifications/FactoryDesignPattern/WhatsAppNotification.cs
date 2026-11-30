namespace DesignPatterns.FactoryDesignPattern;

internal class WhatsAppNotification : INotification
{
    public void Notify(string message)
    {
        Console.WriteLine($"Sending WhatsApp notification: {message}");
    }
}
