using NNostr.Client;

namespace JustBazar.Web.Interfaces;

public interface INostrBrowserService
{
    Task<bool> HasNostr();
    Task<string> GetPublicKey();
    Task<string?> GetStoredPublicKey();
    Task ClearLocalStorage();
    Task<NostrEvent> SignEvent(NostrEvent eventData);
}