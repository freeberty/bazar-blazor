namespace blazor_client.Common.Models;

public class NostrConfig
{
    public string RelayDomain { get; set; } = string.Empty;
    
    public string RelayUrl => $"wss://{RelayDomain}";
    public string PaymentApiUrl => $"https://{RelayDomain}";
}