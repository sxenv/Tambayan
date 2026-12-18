using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;
using Tambayan.Services;

namespace Tambayan.Controllers;

[Authorize]
public class CrowdPulsesController(IVenuePulseService pulseService, ApplicationDbContext context) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int venueId, string crowdLevel, string? vibeNote)
    {
        if (!CrowdLevels.All.Contains(crowdLevel))
            return RedirectToAction("Details", "Venues", new { id = venueId });

        var userId = User.GetUserId();
        if (userId <= 0)
            return Challenge();

        var venue = await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueID == venueId);
        if (venue is null || !venue.IsApproved)
            return NotFound();

        // Owners post an official status instead of community check-ins at their own place
        if (venue.IsVerifiedOwner(userId))
        {
            TempData["ClaimMessage"] = "You're the verified owner, so post your update under Official Status.";
            return RedirectToAction("Details", "Venues", new { id = venueId });
        }

        var pulse = new CrowdPulse
        {
            VenueID = venueId,
            UserID = userId,
            CrowdLevel = crowdLevel,
            VibeNote = vibeNote,
            CheckedInAt = DateTime.UtcNow
        };

        await pulseService.RecordPulseAsync(pulse);
        return RedirectToAction("Details", "Venues", new { id = venueId });
    }
}