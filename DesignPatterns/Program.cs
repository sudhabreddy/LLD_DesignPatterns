using DesignPatterns.Services;

var notificationService = new NotificationService();

notificationService.SendNotification(NotificationChannels.WhatsApp, "Hello, World!");

// Unknown channels (e.g. from user input) still throw.
try
{
    notificationService.SendNotification("email", "Hello, World!");
}
catch (UnsupportedNotificationChannelException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
