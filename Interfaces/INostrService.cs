using NNostr.Client;

namespace JustBazar.Web.Interfaces;

public interface INostrService
{
    Task<string> GetPublicKey();
    Task PublishEvent(NostrEvent eventData);
    Task<IEnumerable<NostrEvent>> SubscribeToEvents(NostrFilter filter);
    Task<bool> IsConnected();
    Task Connect();
    Task Disconnect();
}

public class NostrFilter
{
    public List<string>? Ids { get; set; }
    public List<string>? Authors { get; set; }
    public List<int>? Kinds { get; set; }
    public List<List<string>>? Tags { get; set; }
    public long? Since { get; set; }
    public long? Until { get; set; }
    public int? Limit { get; set; }
}