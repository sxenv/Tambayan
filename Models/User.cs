using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class User
{
    public int UserID { get; set; }

    [StringLength(60)]
    public string? Country { get; set; }

    [StringLength(300)]
    public string? Bio { get; set; }

    [StringLength(500)]
    public string? AvatarUrl { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Role { get; set; } = "Visitor"; // "Visitor" or "VenueOwner"

    [Range(0, int.MaxValue)]
    public int ScoutPoints { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Venue> OwnedVenues { get; set; } = [];
    public ICollection<CrowdPulse> CrowdPulses { get; set; } = [];
    public ICollection<VenueReview> Reviews { get; set; } = [];
    public ICollection<VenueQuestion> QuestionsAsked { get; set; } = [];
    public ICollection<SpotList> SpotLists { get; set; } = [];
    public ICollection<PlaceEntry> PlaceEntries { get; set; } = [];
}