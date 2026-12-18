using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;

namespace Tambayan.ViewComponents;

// The bell in the navbar with the number of unread notifications.
public class NotificationBellViewComponent(ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.GetUserId();
        if (userId <= 0)
            return Content(string.Empty);

        var unread = await context.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserID == userId && !n.IsRead);

        return View(unread);
    }
}
