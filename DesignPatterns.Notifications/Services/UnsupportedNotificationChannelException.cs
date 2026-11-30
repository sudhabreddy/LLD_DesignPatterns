namespace DesignPatterns.Services;

/// <summary>
/// Thrown when a notification is requested for a channel that has no registered factory.
/// </summary>
public sealed class UnsupportedNotificationChannelException : ArgumentException
{
    public UnsupportedNotificationChannelException(string channel, IEnumerable<string> supportedChannels)
        : this(channel, supportedChannels.ToArray())
    {
    }

    private UnsupportedNotificationChannelException(string channel, IReadOnlyCollection<string> supportedChannels)
        : base(
            $"Notification channel '{channel}' is not supported. " +
            $"Supported channels: {string.Join(", ", supportedChannels)}.",
            nameof(channel))
    {
        Channel = channel;
        SupportedChannels = supportedChannels;
    }

    /// <summary>The channel that was requested.</summary>
    public string Channel { get; }

    /// <summary>The channels that are registered.</summary>
    public IReadOnlyCollection<string> SupportedChannels { get; }
}
