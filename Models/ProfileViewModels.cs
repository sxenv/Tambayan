using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Tambayan.Models;

public class PlaceItemViewModel
{
    // Friends
    public FriendState FriendState { get; set; } = FriendState.None;
    public int? FriendshipID { get; set; }
    public int FriendCount { get; set; }
    public int VenueID { get; set; }


    public string VenueName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public PlaceListType ListType { get; set; }
    public int? Rating { get; set; }
    public int? Rank { get; set; }
    public DateTime AddedAt { get; set; }
}

public class ProfileViewModel
{
    public int UserID { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = "Visitor";
    public string? Country { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public int ScoutPoints { get; set; }
    public DateTime JoinedAt { get; set; }

    public bool IsOwner { get; set; }
    public string ActiveTab { get; set; } = "visited";
    // Friends
    public FriendState FriendState { get; set; } = FriendState.None;
    public int? FriendshipID { get; set; }
    public int FriendCount { get; set; }
    public int CommentCount { get; set; }
    public int ReviewCount { get; set; }

    public List<PlaceItemViewModel> Visited { get; set; } = [];
    public List<PlaceItemViewModel> Favourites { get; set; } = [];

    // Saved spots grouped by the tag (list name) they were saved under - one folder per tag.
    // Only filled for the profile owner, because saved spots are private.
    public List<SavedFolderViewModel> SavedFolders { get; set; } = [];
    public List<PlaceItemViewModel> WantToVisit { get; set; } = [];
    public List<PlaceItemViewModel> TopPicks { get; set; } = [];

    // Visited places not yet in the top 10 (only filled for the profile owner)
    public List<PlaceItemViewModel> TopCandidates { get; set; } = [];
}

public class EditProfileViewModel
{
    public int UserID { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Display name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Country { get; set; }

    [StringLength(300)]
    public string? Bio { get; set; }

    // "keep" (keep uploaded photo) or an animal key such as "cat"
    public string AvatarChoice { get; set; } = "keep";

    // Photo the user is currently using, if they uploaded one
    public string? CurrentPhotoUrl { get; set; }

    // New picture chosen from the user's own device
    public IFormFile? Photo { get; set; }
}

public class PlaceActionsViewModel
{
    public int VenueID { get; set; }
    public bool IsAuthenticated { get; set; }
    public bool IsFavourite { get; set; }
    public bool IsWantToVisit { get; set; }
    public int? VisitedRating { get; set; }
    public string ReturnUrl { get; set; } = "/";
}

public class ProfileBadgeViewModel
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
}

public class SavedFolderViewModel
{
    public string Tag { get; set; } = string.Empty;
    public List<PlaceItemViewModel> Items { get; set; } = [];
}
