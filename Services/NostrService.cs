using NNostr.Client;
using NBitcoin.Secp256k1;
using System.Security.Cryptography;

namespace blazor_client.Services;

public class NostrService : IAsyncDisposable
{
    private readonly NostrClient _client;
    private const string RELAY_URL = "wss://justbazar-relay.fly.dev";
    private readonly Dictionary<string, List<Action<NostrEvent[]>>> _subscribers = new();

    public NostrService()
    {
        _client = new NostrClient(new Uri(RELAY_URL));
        _client.EventsReceived += OnEventsReceived!;
        _ = _client.Connect();
    }

    private void OnEventsReceived(object? sender, (string subscriptionId, NostrEvent[] events) args)
    {
        if (_subscribers.TryGetValue(args.subscriptionId, out var handlers))
        {
            foreach (var handler in handlers)
            {
                handler(args.events);
            }
        }
    }

    public void SubscribeToAuctions(string subscriptionId, Action<NostrEvent[]> onAuctionsReceived)
    {
        if (!_subscribers.ContainsKey(subscriptionId))
        {
            _subscribers[subscriptionId] = new List<Action<NostrEvent[]>>();
            
            _client.CreateSubscription(subscriptionId, new[]
            {
                new NostrSubscriptionFilter
                {
                    Kinds = new[] { 33222 } // Auction event kind
                }
            });
        }
        
        _subscribers[subscriptionId].Add(onAuctionsReceived);
    }

    public void UnsubscribeFromAuctions(string subscriptionId, Action<NostrEvent[]> handler)
    {
        if (_subscribers.TryGetValue(subscriptionId, out var handlers))
        {
            handlers.Remove(handler);
            if (!handlers.Any())
            {
                _subscribers.Remove(subscriptionId);
                _client.CloseSubscription(subscriptionId);
            }
        }
    }

    public async Task PublishEventAsync(NostrEvent signedEvent)
    {
        await _client.SendEventsAndWaitUntilReceived(new[] { signedEvent }, CancellationToken.None);
    }

    public async Task PublishAuction(string title, string description, long bidStepSats, long durationDays)
    {
        var newEvent = new NostrEvent
        {
            Kind = 33222,
            Content = System.Text.Json.JsonSerializer.Serialize(new
            {
                title,
                description,
                bidStepSats,
                startTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                finishTimestamp = DateTimeOffset.UtcNow.AddDays(durationDays).ToUnixTimeSeconds()
            })
        };

        await _client.SendEventsAndWaitUntilReceived(new[] { newEvent }, CancellationToken.None);
    }

    public async Task PublishBid(string auctionId, long amount)
    {
        var newEvent = new NostrEvent
        {
            Kind = 1077,
            Content = amount.ToString(),
            Tags = new List<NostrEventTag>
            {
                new NostrEventTag 
                { 
                    TagIdentifier = "e", 
                    Data = new List<string> { auctionId, "root" }
                }
            }
        };
        await _client.SendEventsAndWaitUntilReceived(new[] { newEvent }, CancellationToken.None);
    }

    public async ValueTask DisposeAsync()
    {
        if (_client != null)
        {
            await Task.Run(() => _client.Disconnect());
        }
    }
}