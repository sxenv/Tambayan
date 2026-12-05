using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class SpotList
{
    public int ListID { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }

    public int VenueID { get; set; }
    public Venue? Venue { get; set; }

    [Required, StringLength(120)]
    public string ListTitle { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Notes { get; set; }
}