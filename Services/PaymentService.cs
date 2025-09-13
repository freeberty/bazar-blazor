using blazor_client.Common.Models;
using Microsoft.Extensions.Options;

namespace blazor_client.Services;

public class PaymentService
{
    private readonly HttpClient _httpClient;
    private readonly NostrConfig _config;

    public PaymentService(HttpClient httpClient, IOptions<NostrConfig> config)
    {
        _httpClient = httpClient;
        _config = config.Value;
    }

    public async Task<string> GetInvoiceAsync(string eventId)
    {
        try
        {
            var url = $"{_config.PaymentApiUrl}/pay-for-event?id={eventId}";
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "69420");

            var response = await _httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Payment request failed");
            }

            return await response.Content.ReadAsStringAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get invoice: {ex.Message}", ex);
        }
    }
}