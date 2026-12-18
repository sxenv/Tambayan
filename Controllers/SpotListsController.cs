using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

[Authorize]
public class SpotListsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var lists = await context.SpotLists
            .AsNoTracking()
            .Include(s => s.Venue)
            .Where(s => s.UserID == userId)
            .OrderBy(s => s.ListTitle)
            .ToListAsync();

        return View(lists);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int venueId, string? listTitle, string? returnUrl)
    {
        var userId = User.GetUserId();
        if (userId == 0)
            return Challenge();

        var title = string.IsNullOrWhiteSpace(listTitle) ? "My Favorites" : listTitle.Trim();
        if (title.Length > 120)
            title = title[..120];

        // Same tag typed in a different case goes into the same folder
        var existingTitle = await context.SpotLists
            .Where(s => s.UserID == userId && s.ListTitle.ToLower() == title.ToLower())
            .Select(s => s.ListTitle)
            .FirstOrDefaultAsync();
        if (existingTitle is not null)
            title = existingTitle;

        var venueExists = await context.Venues.AnyAsync(v => v.VenueID == venueId && v.ApprovalStatus == SubmissionStatus.Approved);
        if (!venueExists)
        {
            TempData["SaveError"] = "That spot could not be found.";
            return RedirectToAction("Index", "Venues");
        }

        var alreadySaved = await context.SpotLists.AnyAsync(s =>
            s.UserID == userId && s.VenueID == venueId && s.ListTitle == title);

        if (alreadySaved)
        {
            if (Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl!);

            TempData["SaveInfo"] = $"That spot is already in \"{title}\".";
            return RedirectToAction(nameof(Index));
        }

        context.SpotLists.Add(new SpotList
        {
            UserID = userId,
            VenueID = venueId,
            ListTitle = title
        });
        await context.SaveChangesAsync();

        // Saved from a card: stay on the same page so the button turns into "Saved"
        if (Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl!);

        TempData["SaveSuccess"] = $"Saved to \"{title}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();
        var item = await context.SpotLists.FirstOrDefaultAsync(s => s.ListID == id && s.UserID == userId);
        if (item is not null)
        {
            context.SpotLists.Remove(item);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}