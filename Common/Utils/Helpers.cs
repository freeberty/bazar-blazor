using System.Text.RegularExpressions;

namespace blazor_client.Common.Utils;

public static class Helpers
{
    public static string ShortenPubkey(string? pubkey, int start = 8, int end = 8)
    {
        if (string.IsNullOrEmpty(pubkey)) return string.Empty;
        if (pubkey.Length <= start + end) return pubkey;
        
        return $"{pubkey[..start]}...{pubkey[^end..]}";
    }

    public static (List<string> ImageUrls, string CleanDescription) ParseImagesFromDescription(string description, bool multiple = true)
    {
        var imageRegex = new Regex(@"https?://[^\s<>""]+?\.(?:jpg|jpeg|png)(?:\?[^\s<>""]*)?", RegexOptions.IgnoreCase);
        var matches = imageRegex.Matches(description);
        
        var images = multiple ? matches.Select(m => m.Value).ToList() : matches.Take(1).Select(m => m.Value).ToList();
        var cleanDescription = imageRegex.Replace(description, "").Trim();
        
        return (images, cleanDescription);
    }

    public static string GetRelativeTime(long unixTimestamp)
    {
        var dateTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
        var now = DateTimeOffset.UtcNow;
        var diff = now - dateTime;

        return diff.TotalMinutes switch
        {
            < 1 => "just now",
            < 60 => $"{(int)diff.TotalMinutes}m ago",
            < 24 * 60 => $"{(int)diff.TotalHours}h ago",
            < 30 * 24 * 60 => $"{(int)diff.TotalDays}d ago",
            _ => dateTime.ToString("MMM d, yyyy")
        };
    }

    public static string FormatTimeRemaining(long endTimestamp)
    {
        var endTime = DateTimeOffset.FromUnixTimeSeconds(endTimestamp);
        var now = DateTimeOffset.UtcNow;
        var remaining = endTime - now;

        if (remaining.TotalSeconds <= 0)
        {
            return "Ended";
        }

        return remaining.TotalDays switch
        {
            >= 1 => $"{(int)remaining.TotalDays}d {remaining.Hours}h remaining",
            _ when remaining.TotalHours >= 1 => $"{(int)remaining.TotalHours}h {remaining.Minutes}m remaining",
            _ => $"{(int)remaining.TotalMinutes}m remaining"
        };
    }
}