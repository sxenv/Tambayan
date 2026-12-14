using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class VenueReview
{
    public int ReviewID { get; set; }

    public int VenueID { get; set; }
    public Venue? Venue { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(600)]
    public string? Comment { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public DateTime VisitDate { get; set; } = DateTime.UtcNow;
}