using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class CrowdPulse
{
    public int PulseID { get; set; }

    public int VenueID { get; set; }
    public Venue? Venue { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }

    [Required, StringLength(30)]
    public string CrowdLevel { get; set; } = "Maluwag"; // Maluwag, Moderate, Full

    [StringLength(240)]
    public string? VibeNote { get; set; }

    public DateTime CheckedInAt { get; set; } = DateTime.UtcNow;
}
