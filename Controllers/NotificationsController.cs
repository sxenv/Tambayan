using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;

namespace Tambayan.Controllers;

// Every action only ever touches the logged-in user's own notifications.
[Authorize]
public class NotificationsController(ApplicationDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var items = await context.Notifications
            .AsNoTracking()
            .Where(n => n.UserID == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(100)
            .ToListAsync();

        return View(items);
    }

    // Marks one notification as read, then sends the user to what it is about.
    [HttpGet]
    public async Task<IActionResult> Open(int id)
    {
        var userId = User.GetUserId();
        var n = await context.Notifications.FirstOrDefaultAsync(x => x.NotificationID == id && x.UserID == userId);
        if (n is null) return NotFound();

        if (!n.IsRead)
        {
            n.IsRead = true;
            await context.SaveChangesAsync();
        }

        if (!string.IsNullOrWhiteSpace(n.Link) && Url.IsLocalUrl(n.Link))
            return LocalRedirect(n.Link);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        var userId = User.GetUserId();
        await context.Notifications
            .Where(n => n.UserID == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

        return RedirectToAction(nameof(Index));
    }
}
