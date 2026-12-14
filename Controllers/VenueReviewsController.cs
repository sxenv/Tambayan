using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

[Authorize]
public class VenueReviewsController(ApplicationDbContext context, IWebHostEnvironment env) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Create(VenueReview review, IFormFile? reviewPhoto)
    {
        var currentUserId = User.GetUserId();
        review.UserID = currentUserId > 0 ? currentUserId : 1;
        review.VisitDate = DateTime.UtcNow;

        if (!ModelState.IsValid)
            return RedirectToAction("Details", "Venues", new { id = review.VenueID });

        if (reviewPhoto is { Length: > 0 })
        {
            var savedUrl = await ImageUploadHelper.SaveImageAsync(reviewPhoto, env.WebRootPath, "reviews");
            if (savedUrl is null)
            {
                TempData["UploadError"] = "Invalid image. Please upload a JPG, PNG, GIF, or WEBP under 5 MB.";
                return RedirectToAction("Details", "Venues", new { id = review.VenueID });
            }
            review.ImageUrl = savedUrl;
        }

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