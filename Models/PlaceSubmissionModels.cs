namespace Tambayan.Models;

public class PlaceReviewRow
{
    public Venue Venue { get; set; } = null!;
    public string SubmitterName { get; set; } = string.Empty;
    public string SubmitterEmail { get; set; } = string.Empty;
    public bool PossibleDuplicate { get; set; }
}

public class AdminQueueViewModel
{
    public int PendingPlaces { get; set; }
    public int PendingClaims { get; set; }
}
