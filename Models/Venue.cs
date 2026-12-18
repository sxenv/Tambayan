using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class Venue
{
    public int VenueID { get; set; }

    public int OwnerID { get; set; }
    public User? Owner { get; set; }

    [Required, StringLength(120)]
    public string VenueName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Category { get; set; } = string.Empty; // Cafe, Study Hub, Tambayan

    [Required, StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string OfficialStatus { get; set; } = "Maluwag"; // Maluwag, Moderate, Full

    public DateTime OfficialStatusUpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsOwnerVerified { get; set; }   // true once an admin approves a claim
    public ICollection<OwnershipClaim> OwnershipClaims { get; set; } = [];

    public bool IsVerifiedOwner(int userId) => IsOwnerVerified && userId > 0 && OwnerID == userId;

    // ---- Admin approval ----
    // New places start as "Pending" and are hidden from the public until an admin approves them.
    [Required, StringLength(20)]
    public string ApprovalStatus { get; set; } = SubmissionStatus.Pending;   // Pending, Approved, Rejected

    public int? SubmittedByID { get; set; }                  // who added it (OwnerID changes once a claim is approved)
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public int? ReviewedByID { get; set; }

    [StringLength(500)]
    public string? ReviewNote { get; set; }                  // the admin's reason when rejected

    public bool IsApproved => ApprovalStatus == SubmissionStatus.Approved;

    [StringLength(200)]
    public string? VibeTags { get; set; } // e.g., Wi-Fi, Outlets, Quiet

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(100)]
    public string? ImageFileName { get; set; }   // random name of the uploaded photo

    // Not a database column (it has no setter)
    public string? ImageUrl => string.IsNullOrWhiteSpace(ImageFileName)
        ? null
        : $"/uploads/venues/{ImageFileName}";

    public ICollection<CrowdPulse> CrowdPulses { get; set; } = [];
    public ICollection<VenueReview> Reviews { get; set; } = [];
    public ICollection<VenueQuestion> Questions { get; set; } = [];
    public ICollection<SpotList> SpotLists { get; set; } = [];
}