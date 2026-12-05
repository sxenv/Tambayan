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
    public async Task<IActionResult> Create(SpotList spotList)
    {
        spotList.UserID = User.GetUserId();

        if (!ModelState.IsValid)
            return RedirectToAction("Details", "Venues", new { id = spotList.VenueID });

        context.SpotLists.Add(spotList);
        await context.SaveChangesAsync();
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