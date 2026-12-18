using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

// Every action here only ever changes the logged-in user's own lists.
[Authorize]
public class MyPlacesController(ApplicationDbContext context) : Controller
{
    private const int MaxTopPicks = 10;

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> ToggleFavourite(int venueId, string? returnUrl)
        => Toggle(venueId, PlaceListType.Favourite, returnUrl);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> ToggleWantToVisit(int venueId, string? returnUrl)
        => Toggle(venueId, PlaceListType.WantToVisit, returnUrl);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkVisited(int venueId, int rating, string? returnUrl)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Forbid();
        if (rating < 1 || rating > 5) return BadRequest();
        if (!await context.Venues.AnyAsync(v => v.VenueID == venueId && v.ApprovalStatus == SubmissionStatus.Approved)) return NotFound();

        var entries = await context.PlaceEntries
            .Where(p => p.UserID == userId && p.VenueID == venueId
                        && (p.ListType == PlaceListType.Visited || p.ListType == PlaceListType.WantToVisit))
            .ToListAsync();

        var visited = entries.FirstOrDefault(e => e.ListType == PlaceListType.Visited);
        if (visited is null)
        {
            context.PlaceEntries.Add(new PlaceEntry
            {
                UserID = userId,
                VenueID = venueId,
                ListType = PlaceListType.Visited,
                Rating = rating
            });
        }
        else
        {
            visited.Rating = rating;
        }

        // Once you've been there, it leaves the wishlist
        var wish = entries.FirstOrDefault(e => e.ListType == PlaceListType.WantToVisit);
        if (wish is not null)
            context.PlaceEntries.Remove(wish);

        await TrySaveAsync();
        return Back(returnUrl, venueId);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveVisited(int venueId, string? returnUrl)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Forbid();

        var entries = await context.PlaceEntries
            .Where(p => p.UserID == userId && p.VenueID == venueId
                        && (p.ListType == PlaceListType.Visited || p.ListType == PlaceListType.TopPick))
            .ToListAsync();

        if (entries.Count > 0)
        {
            context.PlaceEntries.RemoveRange(entries);
            await TrySaveAsync();
            await RenumberTopPicksAsync(userId);
        }

        return Back(returnUrl, venueId);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTopPick(int venueId, string? returnUrl)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Forbid();

        var wasVisited = await context.PlaceEntries.AnyAsync(p =>
            p.UserID == userId && p.VenueID == venueId && p.ListType == PlaceListType.Visited);
        if (!wasVisited) return BadRequest();

        var tops = await context.PlaceEntries
            .Where(p => p.UserID == userId && p.ListType == PlaceListType.TopPick)
            .ToListAsync();

        if (tops.Count < MaxTopPicks && tops.All(t => t.VenueID != venueId))
        {
            context.PlaceEntries.Add(new PlaceEntry
            {
                UserID = userId,
                VenueID = venueId,
                ListType = PlaceListType.TopPick,
                Rank = tops.Count + 1
            });
            await TrySaveAsync();
        }

        return Back(returnUrl, venueId);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveTopPick(int venueId, string? returnUrl)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Forbid();

        var entry = await context.PlaceEntries.FirstOrDefaultAsync(p =>
            p.UserID == userId && p.VenueID == venueId && p.ListType == PlaceListType.TopPick);

        if (entry is not null)
        {
            context.PlaceEntries.Remove(entry);
            await TrySaveAsync();
            await RenumberTopPicksAsync(userId);
        }

        return Back(returnUrl, venueId);
    }

    // Called by the drag-and-drop script with the new order of venue IDs
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReorderTop([FromBody] int[] venueIds)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Forbid();

        var tops = await context.PlaceEntries
            .Where(p => p.UserID == userId && p.ListType == PlaceListType.TopPick)
            .ToListAsync();

        var sameSet = venueIds is not null
            && venueIds.Length == tops.Count
            && venueIds.Distinct().Count() == venueIds.Length
            && venueIds.All(id => tops.Any(t => t.VenueID == id));

        if (!sameSet) return BadRequest();

        for (var i = 0; i < venueIds!.Length; i++)
            tops.First(t => t.VenueID == venueIds[i]).Rank = i + 1;

        await context.SaveChangesAsync();
        return Ok();
    }

    private async Task<IActionResult> Toggle(int venueId, PlaceListType type, string? returnUrl)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Forbid();
        if (!await context.Venues.AnyAsync(v => v.VenueID == venueId && v.ApprovalStatus == SubmissionStatus.Approved)) return NotFound();

        var existing = await context.PlaceEntries.FirstOrDefaultAsync(p =>
            p.UserID == userId && p.VenueID == venueId && p.ListType == type);

        if (existing is null)
            context.PlaceEntries.Add(new PlaceEntry { UserID = userId, VenueID = venueId, ListType = type });
        else
            context.PlaceEntries.Remove(existing);

        await TrySaveAsync();
        return Back(returnUrl, venueId);
    }

    private async Task RenumberTopPicksAsync(int userId)
    {
        var tops = await context.PlaceEntries
            .Where(p => p.UserID == userId && p.ListType == PlaceListType.TopPick)
            .OrderBy(p => p.Rank)
            .ToListAsync();

        for (var i = 0; i < tops.Count; i++)
            tops[i].Rank = i + 1;

        await TrySaveAsync();
    }

    // A double-tap can hit the unique index; treat that as "already done"
    private async Task<bool> TrySaveAsync()
    {
        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }

    private IActionResult Back(string? returnUrl, int venueId)
        => !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Details", "Venues", new { id = venueId });
}
