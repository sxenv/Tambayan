namespace Tambayan.Helpers;

public static class MapHelper
{
    // Opens Google Maps (or the Maps app on a phone) on the address posted for the venue.
    public static string MapUrl(string? venueName, string? address)
    {
        var query = string.Join(", ", new[] { venueName, address }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        return "https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(query);
    }
}
