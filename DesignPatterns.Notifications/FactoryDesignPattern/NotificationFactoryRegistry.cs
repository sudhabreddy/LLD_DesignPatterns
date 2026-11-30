namespace DesignPatterns.FactoryDesignPattern;

internal class NotificationFactoryRegistry
{
    private readonly Dictionary<string, INotificationFactory> _factories =
        new(StringComparer.OrdinalIgnoreCase);

    public NotificationFactoryRegistry Register(string channel, INotificationFactory factory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channel);
        ArgumentNullException.ThrowIfNull(factory);

        if (!_factories.TryAdd(channel, factory))
        {
            throw new InvalidOperationException($"A factory is already registered for channel '{channel}'.");
        }

        return this;
    }

    public INotificationFactory GetFactory(string channel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channel);

        if (!_factories.TryGetValue(channel, out var factory))
        {
            throw new KeyNotFoundException(
                $"No notification factory registered for channel '{channel}'. " +
                $"Registered channels: {string.Join(", ", _factories.Keys)}.");
        }

        return factory;
    }

    public IReadOnlyCollection<string> Channels => _factories.Keys;
}
