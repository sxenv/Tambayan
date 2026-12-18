using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

[Authorize]
public class VenueReviewsController(ApplicationDbContext context) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VenueReview review)
    {
        if (!await context.Venues.AnyAsync(v => v.VenueID == review.VenueID && v.ApprovalStatus == SubmissionStatus.Approved))
            return NotFound();

        var currentUserId = User.GetUserId();
        review.UserID = currentUserId > 0 ? currentUserId : 1;
        review.VisitDate = DateTime.UtcNow;

        if (!ModelState.IsValid)
            return RedirectToAction("Details", "Venues", new { id = review.VenueID });

        context.VenueReviews.Add(review);

        var user = await context.Users.FindAsync(review.UserID);
        if (user is not null)
        {
            user.ScoutPoints += 1;
        }

        await context.SaveChangesAsync();
        return RedirectToAction("Details", "Venues", new { id = review.VenueID });
    }
}