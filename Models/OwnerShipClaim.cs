using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class OwnershipClaim
{
    [Key]
    public int ClaimID { get; set; }

    public int VenueID { get; set; }
    public Venue? Venue { get; set; }

    // Plain id (no navigation), so your DbContext doesn't need changes
    public int UserID { get; set; }

    [Required, StringLength(150)]
    public string BusinessName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string ProofType { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string ProofFileName { get; set; } = string.Empty;   // random name on disk

    [Required, StringLength(200)]
    public string OriginalFileName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Notes { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = "Pending";   // Pending, Approved, Rejected

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public int? ReviewedByID { get; set; }

    [StringLength(500)]
    public string? ReviewNote { get; set; }
}

public class ClaimReviewRow
{
    public OwnershipClaim Claim { get; set; } = null!;
    public string ClaimantName { get; set; } = string.Empty;
    public string ClaimantEmail { get; set; } = string.Empty;
}