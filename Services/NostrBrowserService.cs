using Microsoft.JSInterop;
using NNostr.Client;
using JustBazar.Web.Interfaces;
using JustBazar.Constants;

namespace blazor_client.Services;

public class NostrBrowserService : INostrBrowserService
{
    private readonly IJSRuntime _jsRuntime;
    private readonly ILocalStorageService _localStorage;
    private string? _cachedPublicKey;

    public async Task<bool> HasNostr()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<bool>("eval", "typeof window.nostr !== 'undefined'");
        }
        catch
        {
            return false;
        }
    }

    public NostrBrowserService(IJSRuntime jsRuntime, ILocalStorageService localStorage)
    {
        _jsRuntime = jsRuntime;
        _localStorage = localStorage;
    }

    public async Task<string> GetPublicKey()
    {
        _cachedPublicKey = await _jsRuntime.InvokeAsync<string>("nostr.getPublicKey");
        await _localStorage.SetItem(LocalStorageParameters.USER_PUBKEY, _cachedPublicKey);
        return _cachedPublicKey;
    }

    public async Task<string?> GetStoredPublicKey()
    {
        return await _localStorage.GetItem(LocalStorageParameters.USER_PUBKEY);
    }

    public async Task ClearLocalStorage()
    {
        _cachedPublicKey = null;
        await _localStorage.RemoveItem(LocalStorageParameters.USER_PUBKEY);
    }

    public async Task<NostrEvent> SignEvent(NostrEvent eventData)
    {
        try
        {
            return await _jsRuntime.InvokeAsync<NostrEvent>("nostr.signEvent", eventData);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to sign event: {ex.Message}");
            throw;
        }
    }
}
