using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public enum PlaceListType
{
    Visited = 1,
    Favourite = 2,   // no longer used by the UI; kept so old rows in the database still map
    WantToVisit = 3,
    TopPick = 4
}

public class PlaceEntry
{
    public int PlaceEntryID { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }

    public int VenueID { get; set; }
    public Venue? Venue { get; set; }

    public PlaceListType ListType { get; set; }

    // Only used for Visited (1-5 stars)
    [Range(1, 5)]
    public int? Rating { get; set; }

    // Only used for TopPick (1-10, set by drag and drop)
    public int? Rank { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
