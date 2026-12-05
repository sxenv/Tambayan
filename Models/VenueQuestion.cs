using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class VenueQuestion
{
    public int QuestionID { get; set; }

    public int VenueID { get; set; }
    public Venue? Venue { get; set; }

    public int AskedByUserID { get; set; }
    public User? AskedByUser { get; set; }

    [Required, StringLength(400)]
    public string QuestionText { get; set; } = string.Empty;

    [StringLength(600)]
    public string? AnswerText { get; set; }

    public DateTime? AnsweredAt { get; set; }
}