using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;
using Tambayan.Services;

namespace Tambayan.Controllers;

[Authorize]
public class PlaceSubmissionsController(ApplicationDbContext context, INotificationService notifications) : Controller
{
    // ---------- Anyone logged in: see the status of the places I submitted ----------

    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var userId = User.GetUserId();
        var places = await context.Venues
            .AsNoTracking()
            .Where(v => v.SubmittedByID == userId)
            .OrderByDescending(v => v.SubmittedAt)
            .ToListAsync();

        return View(places);
    }

    // ---------- Admin: review pending places ----------

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Review()
    {
        var pending = await context.Venues
            .AsNoTracking()
            .Where(v => v.ApprovalStatus == SubmissionStatus.Pending)
            .OrderBy(v => v.SubmittedAt)
            .ToListAsync();

        var submitterIds = pending.Select(v => v.SubmittedByID ?? v.OwnerID).Distinct().ToList();
        var users = await context.Users
            .AsNoTracking()
            .Where(u => submitterIds.Contains(u.UserID))
            .ToDictionaryAsync(u => u.UserID);

        // Helps the admin spot duplicates: a live place that already has the same name
        var pendingNames = pending.Select(v => v.VenueName).Distinct().ToList();
        var liveNames = (await context.Venues
                .AsNoTracking()
                .Approved()
                .Where(v => pendingNames.Contains(v.VenueName))
                .Select(v => v.VenueName)
                .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var rows = pending.Select(v =>
        {
            var submitterId = v.SubmittedByID ?? v.OwnerID;
            users.TryGetValue(submitterId, out var u);
            return new PlaceReviewRow
            {
                Venue = v,
                SubmitterName = u?.FullName ?? "(unknown user)",
                SubmitterEmail = u?.Email ?? string.Empty,
                PossibleDuplicate = liveNames.Contains(v.VenueName)
            };
        }).ToList();

        return View(rows);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Approve(int id)
    {
        var venue = await context.Venues.FirstOrDefaultAsync(v => v.VenueID == id);
        if (venue is null) return NotFound();

        if (venue.ApprovalStatus != SubmissionStatus.Pending)
        {
            TempData["ReviewMessage"] = "That place was already reviewed.";
            return RedirectToAction(nameof(Review));
        }

        var now = DateTime.UtcNow;
        venue.ApprovalStatus = SubmissionStatus.Approved;
        venue.ReviewedAt = now;
        venue.ReviewedByID = User.GetUserId();
        venue.ReviewNote = null;
        venue.UpdatedAt = now;   // so it shows up as "recently updated" once it goes live

        var submitterId = venue.SubmittedByID ?? venue.OwnerID;

        // The +1 ScoutPoint is given now (on approval), not when the place was submitted
        var submitter = await context.Users.FindAsync(submitterId);
        if (submitter is not null)
            submitter.ScoutPoints += 1;

        notifications.Add(
            submitterId,
            NotificationTypes.PlaceApproved,
            "Your place is live!",
            $"\"{venue.VenueName}\" was approved and now appears in the Tambayan directory. You earned +1 ScoutPoint.",
            Url.Action("Details", "Venues", new { id = venue.VenueID }));

        await context.SaveChangesAsync();
        TempData["ReviewMessage"] = $"Approved. {venue.VenueName} is now live.";
        return RedirectToAction(nameof(Review));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Reject(int id, string? reviewNote)
    {
        var venue = await context.Venues.FirstOrDefaultAsync(v => v.VenueID == id);
        if (venue is null) return NotFound();

        if (venue.ApprovalStatus != SubmissionStatus.Pending)
        {
            TempData["ReviewMessage"] = "That place was already reviewed.";
            return RedirectToAction(nameof(Review));
        }

        reviewNote = reviewNote?.Trim();
        if (string.IsNullOrWhiteSpace(reviewNote))
        {
            TempData["ReviewMessage"] = "Please write a reason so the person knows what to fix.";
            return RedirectToAction(nameof(Review));
        }
        if (reviewNote.Length > 500) reviewNote = reviewNote[..500];

        venue.ApprovalStatus = SubmissionStatus.Rejected;
        venue.ReviewedAt = DateTime.UtcNow;
        venue.ReviewedByID = User.GetUserId();
        venue.ReviewNote = reviewNote;

        var submitterId = venue.SubmittedByID ?? venue.OwnerID;
        notifications.Add(
            submitterId,
            NotificationTypes.PlaceRejected,
            "Your place was not approved",
            $"\"{venue.VenueName}\" was rejected. Reason from the admin: {reviewNote} You're welcome to submit it again with the details corrected.",
            Url.Action("Mine", "PlaceSubmissions"));

        await context.SaveChangesAsync();
        TempData["ReviewMessage"] = $"Rejected. {venue.VenueName} was not published and the submitter was notified.";
        return RedirectToAction(nameof(Review));
    }
}
