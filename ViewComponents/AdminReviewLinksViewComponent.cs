using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Models;

namespace Tambayan.ViewComponents;

// Navbar links for admins, with how many things are waiting for review. Renders nothing for non-admins.
public class AdminReviewLinksViewComponent(ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!UserClaimsPrincipal.IsInRole(Roles.Admin))
            return Content(string.Empty);

        var model = new AdminQueueViewModel
        {
            PendingPlaces = await context.Venues.CountAsync(v => v.ApprovalStatus == SubmissionStatus.Pending),
            PendingClaims = await context.Set<OwnershipClaim>().CountAsync(c => c.Status == "Pending")
        };

        return View(model);
    }
}
