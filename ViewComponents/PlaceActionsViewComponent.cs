using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.ViewComponents;

// The "Visited / Favourite / Want to visit" buttons shown on a venue's page.
public class PlaceActionsViewComponent(ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int venueId)
    {
        var model = new PlaceActionsViewModel
        {
            VenueID = venueId,
            ReturnUrl = Request.Path.Value + Request.QueryString.Value
        };

        var userId = UserClaimsPrincipal.GetUserId();
        if (userId > 0)
        {
            model.IsAuthenticated = true;

            var entries = await context.PlaceEntries
                .AsNoTracking()
                .Where(p => p.UserID == userId && p.VenueID == venueId)
                .Select(p => new { p.ListType, p.Rating })
                .ToListAsync();

            model.IsFavourite = entries.Any(e => e.ListType == PlaceListType.Favourite);
            model.IsWantToVisit = entries.Any(e => e.ListType == PlaceListType.WantToVisit);
            model.VisitedRating = entries.FirstOrDefault(e => e.ListType == PlaceListType.Visited)?.Rating;
        }

        return View(model);
    }
}
