namespace Tambayan.Models;

public enum FriendshipStatus
{
    Pending = 0,
    Accepted = 1
}

public class Friendship
{
    public int FriendshipID { get; set; }

    // The user who sent the request
    public int RequesterID { get; set; }
    public User? Requester { get; set; }

    // The user who received the request
    public int AddresseeID { get; set; }
    public User? Addressee { get; set; }

    public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }
}