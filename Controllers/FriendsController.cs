using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

[Authorize]
public class FriendsController(ApplicationDbContext context) : Controller
{
    private sealed class Row
    {
        public FriendshipStatus Status { get; set; }
        public bool SentByMe { get; set; }
        public FriendItemViewModel Item { get; set; } = new();
    }

    // GET: /Friends  -> your friends, requests you received, requests you sent
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var me = User.GetUserId();

        var rows = await context.Friendships
            .AsNoTracking()
            .Where(f => f.RequesterID == me || f.AddresseeID == me)
            .Select(f => new Row
            {
                Status = f.Status,
                SentByMe = f.RequesterID == me,
                Item = new FriendItemViewModel
                {
                    FriendshipID = f.FriendshipID,
                    UserID = f.RequesterID == me ? f.Addressee!.UserID : f.Requester!.UserID,
                    FullName = f.RequesterID == me ? f.Addressee!.FullName : f.Requester!.FullName,
                    AvatarUrl = f.RequesterID == me ? f.Addressee!.AvatarUrl : f.Requester!.AvatarUrl,
                    Country = f.RequesterID == me ? f.Addressee!.Country : f.Requester!.Country,
                    Since = f.RespondedAt ?? f.CreatedAt
                }
            })
            .ToListAsync();

        var model = new FriendsPageViewModel
        {
            Friends = rows.Where(r => r.Status == FriendshipStatus.Accepted)
                .Select(r => r.Item).OrderBy(f => f.FullName).ToList(),
            Incoming = rows.Where(r => r.Status == FriendshipStatus.Pending && !r.SentByMe)
                .Select(r => r.Item).OrderByDescending(f => f.Since).ToList(),
            Outgoing = rows.Where(r => r.Status == FriendshipStatus.Pending && r.SentByMe)
                .Select(r => r.Item).OrderByDescending(f => f.Since).ToList()
        };

        return View(model);
    }

    // POST: /Friends/Add/5  -> send a request to user 5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id, string? returnUrl)
    {
        var me = User.GetUserId();

        if (id == me)
        {
            TempData["FriendError"] = "You can't add yourself as a friend.";
            return Back(returnUrl, id);
        }

        var targetExists = await context.Users.AnyAsync(u => u.UserID == id);
        if (!targetExists)
            return NotFound();

        var existing = await context.Friendships.FirstOrDefaultAsync(f =>
            (f.RequesterID == me && f.AddresseeID == id) ||
            (f.RequesterID == id && f.AddresseeID == me));

        if (existing is null)
        {
            context.Friendships.Add(new Friendship { RequesterID = me, AddresseeID = id });
            await context.SaveChangesAsync();
            TempData["FriendMessage"] = "Friend request sent.";
        }
        else if (existing.Status == FriendshipStatus.Accepted)
        {
            TempData["FriendMessage"] = "You are already friends.";
        }
        else if (existing.RequesterID == me)
        {
            TempData["FriendMessage"] = "Request already sent. Waiting for a reply.";
        }
        else
        {
            // They already asked you, so adding them back just accepts it.
            existing.Status = FriendshipStatus.Accepted;
            existing.RespondedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            TempData["FriendMessage"] = "You are now friends.";
        }

        return Back(returnUrl, id);
    }

    // POST: /Friends/Accept/12  -> accept a request sent to you
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int id, string? returnUrl)
    {
        var me = User.GetUserId();
        var request = await context.Friendships.FirstOrDefaultAsync(f =>
            f.FriendshipID == id && f.AddresseeID == me && f.Status == FriendshipStatus.Pending);

        if (request is not null)
        {
            request.Status = FriendshipStatus.Accepted;
            request.RespondedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            TempData["FriendMessage"] = "Friend request accepted.";
        }

        return Back(returnUrl, null);
    }

    // POST: /Friends/Remove/12  -> decline, cancel, or unfriend
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id, string? returnUrl)
    {
        var me = User.GetUserId();
        var row = await context.Friendships.FirstOrDefaultAsync(f =>
            f.FriendshipID == id && (f.RequesterID == me || f.AddresseeID == me));

        if (row is not null)
        {
            context.Friendships.Remove(row);
            await context.SaveChangesAsync();
            TempData["FriendMessage"] = "Done.";
        }

        return Back(returnUrl, null);
    }

    private IActionResult Back(string? returnUrl, int? profileId)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return profileId is not null
            ? RedirectToAction("Index", "Profile", new { id = profileId })
            : RedirectToAction(nameof(Index));
    }
}