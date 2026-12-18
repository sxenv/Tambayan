using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public static class NotificationTypes
{
    public const string PlaceApproved = "PlaceApproved";
    public const string PlaceRejected = "PlaceRejected";
    public const string ClaimApproved = "ClaimApproved";
    public const string ClaimRejected = "ClaimRejected";
}

// A message from the admins to one user (e.g. "your place was rejected, here's why").
public class Notification
{
    public int NotificationID { get; set; }

    public int UserID { get; set; }

    [Required, StringLength(30)]
    public string Type { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    // Local URL only (e.g. /Venues/Details/5). Always set by the server, never by users.
    [StringLength(200)]
    public string? Link { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
