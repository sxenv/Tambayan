using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

public class ProfileController(ApplicationDbContext context, IWebHostEnvironment env) : Controller
{
    private static readonly string[] ValidTabs = ["visited", "favourites", "want", "top"];
    private const long MaxPhotoBytes = 2 * 1024 * 1024; // 2 MB

    // GET: /Profile            -> your own profile (login required)
    // GET: /Profile/Index/5    -> anyone's public profile (view only)
    [HttpGet]
    public async Task<IActionResult> Index(int? id, string? tab)
    {
        var currentUserId = User.GetUserId();
        var profileId = id ?? currentUserId;
        if (profileId <= 0)
            return Challenge();

        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserID == profileId);

        if (user is null)
            return NotFound();

        var entries = await context.PlaceEntries
            .AsNoTracking()
            .Where(p => p.UserID == profileId)
            .Select(p => new PlaceItemViewModel
            {
                VenueID = p.VenueID,
                VenueName = p.Venue!.VenueName,
                Category = p.Venue.Category,
                Address = p.Venue.Address,
                ListType = p.ListType,
                Rating = p.Rating,
                Rank = p.Rank,
                AddedAt = p.CreatedAt
            })
            .ToListAsync();

        var visited = entries.Where(e => e.ListType == PlaceListType.Visited)
            .OrderByDescending(e => e.AddedAt).ToList();
        var topPicks = entries.Where(e => e.ListType == PlaceListType.TopPick)
            .OrderBy(e => e.Rank).ToList();
        var topIds = topPicks.Select(t => t.VenueID).ToHashSet();

        var isOwner = profileId == currentUserId;

        // Favourites folders: every saved spot with the same tag lands in the same folder
        var savedFolders = new List<SavedFolderViewModel>();
        if (isOwner)
        {
            var saved = await context.SpotLists
                .AsNoTracking()
                .Where(s => s.UserID == profileId && s.Venue!.ApprovalStatus == SubmissionStatus.Approved)
                .Select(s => new
                {
                    s.ListTitle,
                    Item = new PlaceItemViewModel
                    {
                        VenueID = s.VenueID,
                        VenueName = s.Venue!.VenueName,
                        Category = s.Venue.Category,
                        Address = s.Venue.Address
                    }
                })
                .ToListAsync();

            savedFolders = saved
                .GroupBy(s => s.ListTitle, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key)
                .Select(g => new SavedFolderViewModel
                {
                    Tag = g.Key,
                    Items = g.Select(x => x.Item).OrderBy(i => i.VenueName).ToList()
                })
                .ToList();
        }

        var model = new ProfileViewModel
        {
            UserID = user.UserID,
            DisplayName = user.FullName,
            Role = user.Role,
            Country = user.Country,
            Bio = user.Bio,
            AvatarUrl = user.AvatarUrl,
            ScoutPoints = user.ScoutPoints,
            JoinedAt = user.CreatedAt,
            IsOwner = isOwner,
            ActiveTab = ValidTabs.Contains(tab) ? tab! : "visited",
            ReviewCount = await context.VenueReviews.CountAsync(r => r.UserID == profileId),
            CommentCount = await context.VenueQuestions.CountAsync(q => q.AskedByUserID == profileId),
            Visited = visited,
            Favourites = entries.Where(e => e.ListType == PlaceListType.Favourite)
                .OrderByDescending(e => e.AddedAt).ToList(),
            SavedFolders = savedFolders,
            WantToVisit = entries.Where(e => e.ListType == PlaceListType.WantToVisit)
                .OrderByDescending(e => e.AddedAt).ToList(),
            TopPicks = topPicks,
            TopCandidates = isOwner
                ? visited.Where(v => !topIds.Contains(v.VenueID)).OrderBy(v => v.VenueName).ToList()
                : []
        };
        model.FriendCount = await context.Friendships.CountAsync(f =>
            f.Status == FriendshipStatus.Accepted &&
            (f.RequesterID == profileId || f.AddresseeID == profileId));

        if (!isOwner && currentUserId > 0)
        {
            var link = await context.Friendships.AsNoTracking().FirstOrDefaultAsync(f =>
                (f.RequesterID == currentUserId && f.AddresseeID == profileId) ||
                (f.RequesterID == profileId && f.AddresseeID == currentUserId));

            if (link is not null)
            {
                model.FriendshipID = link.FriendshipID;
                model.FriendState = link.Status == FriendshipStatus.Accepted
                    ? FriendState.Friends
                    : link.RequesterID == currentUserId ? FriendState.RequestSent : FriendState.RequestReceived;
            }
        }
        return View(model);
    }

    // GET: /Profile/Edit  (only ever edits the logged-in user)
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserID == User.GetUserId());

        if (user is null)
            return NotFound();

        var hasPhoto = AvatarHelper.IsPhoto(user.AvatarUrl);

        return View(new EditProfileViewModel
        {
            UserID = user.UserID,
            FullName = user.FullName,
            Country = user.Country,
            Bio = user.Bio,
            CurrentPhotoUrl = hasPhoto ? user.AvatarUrl : null,
            AvatarChoice = hasPhoto ? "keep" : AvatarHelper.Animal(user.AvatarUrl, user.UserID).Key
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(5_000_000)]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserID == User.GetUserId());
        if (user is null)
            return NotFound();

        // Needed again if we have to show the form a second time
        model.UserID = user.UserID;
        model.CurrentPhotoUrl = AvatarHelper.IsPhoto(user.AvatarUrl) ? user.AvatarUrl : null;

        // 1) Check the picture from the device (if any)
        string? photoExt = null;
        if (model.Photo is { Length: > 0 })
        {
            if (model.Photo.Length > MaxPhotoBytes)
            {
                ModelState.AddModelError(nameof(model.Photo), "That picture is too big. Please use one under 2 MB.");
            }
            else
            {
                photoExt = await DetectImageExtensionAsync(model.Photo);
                if (photoExt is null)
                    ModelState.AddModelError(nameof(model.Photo), "Please choose a JPG, PNG, GIF or WEBP picture.");
            }
        }

        // 2) Check the animal choice
        var choice = string.IsNullOrWhiteSpace(model.AvatarChoice) ? "keep" : model.AvatarChoice;
        var animal = AvatarHelper.Animals.FirstOrDefault(a => a.Key == choice);
        if (choice != "keep" && animal is null)
            ModelState.AddModelError(nameof(model.AvatarChoice), "Please pick one of the animals.");

        if (!ModelState.IsValid)
            return View(model);

        // 3) Save
        var oldPhotoUrl = AvatarHelper.IsPhoto(user.AvatarUrl) ? user.AvatarUrl : null;

        if (photoExt is not null)
            user.AvatarUrl = await SavePhotoAsync(model.Photo!, user.UserID, photoExt);
        else if (animal is not null)
            user.AvatarUrl = AvatarHelper.AnimalPrefix + animal.Key;
        // else: "keep" -> leave the current picture alone

        user.FullName = model.FullName.Trim();
        user.Country = string.IsNullOrWhiteSpace(model.Country) ? null : model.Country.Trim();
        user.Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim();
        await context.SaveChangesAsync();

        // Throw away the old uploaded picture if it was replaced
        if (oldPhotoUrl is not null && oldPhotoUrl != user.AvatarUrl)
            DeletePhoto(oldPhotoUrl);

        // Refresh the login cookie so the new display name shows up immediately
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToAction(nameof(Index));
    }

    // Looks at the first bytes of the file to be sure it really is a picture
    // (we never trust the file name the user's device sends)
    private static async Task<string?> DetectImageExtensionAsync(IFormFile file)
    {
        var h = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(h.AsMemory(0, h.Length));
        if (read < 12) return null;

        if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return "jpg";
        if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return "png";
        if (h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x38) return "gif";
        if (h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46 &&
            h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50) return "webp";

        return null;
    }

    private async Task<string> SavePhotoAsync(IFormFile file, int userId, string extension)
    {
        var folder = Path.Combine(env.WebRootPath, "uploads", "avatars");
        Directory.CreateDirectory(folder);

        var fileName = $"{userId}-{Guid.NewGuid():N}.{extension}";
        await using var target = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
        await file.CopyToAsync(target);

        return AvatarHelper.PhotoFolder + fileName;
    }

    private void DeletePhoto(string photoUrl)
    {
        var path = Path.Combine(env.WebRootPath, "uploads", "avatars", Path.GetFileName(photoUrl));
        if (System.IO.File.Exists(path))
            System.IO.File.Delete(path);
    }
}
