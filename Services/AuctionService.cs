using blazor_client.Common.Models;
using blazor_client.Common.Utils;
using NNostr.Client;
using System.Text.Json;

namespace blazor_client.Services;

public class AuctionService
{
    private readonly NostrService _nostrService;

    public AuctionService(NostrService nostrService)
    {
        _nostrService = nostrService;
    }

    public Task<List<NostrEvent>> GetAuctionsAsync()
    {
        // This will be implemented when we have the subscription functionality
        // For now, return empty list
        return Task.FromResult(new List<NostrEvent>());
    }

    public Task<List<Bid>> GetBidsForAuctionAsync(string auctionId)
    {
        // This will be implemented when we have bid subscription functionality
        // For now, return empty list
        return Task.FromResult(new List<Bid>());
    }

    public AuctionView? ParseAuctionEvent(NostrEvent auctionEvent)
    {
        try
        {
            var auction = JsonSerializer.Deserialize<Auction>(auctionEvent.Content);
            if (auction == null) return null;

            var (imageUrls, cleanDescription) = Helpers.ParseImagesFromDescription(auction.Description, true);

            return new AuctionView
            {
                Id = auctionEvent.Id,
                Title = auction.Title,
                Description = auction.Description,
                CleanDescription = cleanDescription,
                ImageUrls = imageUrls,
                BidStepSats = auction.BidStepSats,
                StartTimestamp = auction.StartTimestamp,
                FinishTimestamp = auction.FinishTimestamp,
                Status = auction.Status,
                AuthorPubkey = auctionEvent.PublicKey,
                Bids = new List<Bid>()
            };
        }
        catch (Exception)
        {
            return null;
        }
    }

    public Bid? ParseBidEvent(NostrEvent bidEvent)
    {
        try
        {
            if (bidEvent.Kind != 1077) return null;
            
            var auctionTag = bidEvent.Tags?.FirstOrDefault(t => t.TagIdentifier == "e");
            if (auctionTag?.Data == null || !auctionTag.Data.Any()) return null;

            if (!int.TryParse(bidEvent.Content, out var amount)) return null;

            return new Bid
            {
                Id = bidEvent.Id,
                AuctionId = auctionTag.Data.First(),
                Amount = amount,
                BidderPubkey = bidEvent.PublicKey,
                CreatedAt = bidEvent.CreatedAt?.ToUnixTimeSeconds() ?? 0,
                OriginalEvent = bidEvent
            };
        }
        catch (Exception)
        {
            return null;
        }
    }
}