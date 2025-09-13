namespace blazor_client.Common.Models;

public class Auction
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Images { get; set; } = string.Empty;
    public int BidStepSats { get; set; }
    public int DurationMonths { get; set; }
    public long StartTimestamp { get; set; }
    public long FinishTimestamp { get; set; }
    public string Status { get; set; } = "started";
}

public class AuctionFormData
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Images { get; set; } = string.Empty;
    public int BidStepSats { get; set; } = 1000;
    public int DurationDays { get; set; } = 30;
}

public class UserAuction
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
}