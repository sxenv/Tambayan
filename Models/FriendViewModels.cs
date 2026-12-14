namespace Tambayan.Models;

public enum FriendState
{
    None,
    RequestSent,
    RequestReceived,
    Friends
}

public class FriendItemViewModel
{
    public int FriendshipID { get; set; }
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Country { get; set; }
    public DateTime Since { get; set; }
}

public class FriendsPageViewModel
{
    public List<FriendItemViewModel> Friends { get; set; } = [];
    public List<FriendItemViewModel> Incoming { get; set; } = [];
    public List<FriendItemViewModel> Outgoing { get; set; } = [];
}