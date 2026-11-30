namespace DesignPatterns.Services;

/// <summary>
/// Names of the built-in notification channels, for use with
/// <see cref="NotificationService.SendNotification"/>.
/// </summary>
public static class NotificationChannels
{
    public const string Sms = "sms";
    public const string Push = "push";
    public const string WhatsApp = "whatsapp";
}
