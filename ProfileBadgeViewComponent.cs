using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.ViewComponents;

// The round profile picture in the navbar. Tap it to open your profile.
public class ProfileBadgeViewComponent(ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.GetUserId();
        if (userId <= 0)
            return Content(string.Empty);

        var badge = await context.Users
            .AsNoTracking()
            .Where(u => u.UserID == userId)
            .Select(u => new ProfileBadgeViewModel
            {
                UserID = u.UserID,
                FullName = u.FullName,
                AvatarUrl = u.AvatarUrl
            })
            .FirstOrDefaultAsync();

        return badge is null ? Content(string.Empty) : View(badge);
    }
}
