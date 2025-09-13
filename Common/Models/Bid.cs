using NNostr.Client;

namespace blazor_client.Common.Models;

public class Bid
{
    public string Id { get; set; } = string.Empty;
    public string AuctionId { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string BidderPubkey { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
    public NostrEvent? OriginalEvent { get; set; }
}

public class AuctionView
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CleanDescription { get; set; } = string.Empty;
    public List<string> ImageUrls { get; set; } = new();
    public int BidStepSats { get; set; }
    public long StartTimestamp { get; set; }
    public long FinishTimestamp { get; set; }
    public string Status { get; set; } = string.Empty;
    public string AuthorPubkey { get; set; } = string.Empty;
    public List<Bid> Bids { get; set; } = new();
    public Bid? TopBid { get; set; }
}