using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tambayan.Helpers;
using Tambayan.Models;
using Tambayan.Services;

namespace Tambayan.Controllers;

[Authorize]
public class CrowdPulsesController(IVenuePulseService pulseService) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrowdPulse pulse)
    {
        var currentUserId = User.GetUserId();
        if (currentUserId > 0)
        {
            pulse.UserID = currentUserId;
        }
        else if (pulse.UserID <= 0)
        {
            // Fallback to an existing UserID in dbo.Users
            pulse.UserID = 1;
        }

        if (!ModelState.IsValid)
            return RedirectToAction("Details", "Venues", new { id = pulse.VenueID });

        await pulseService.RecordPulseAsync(pulse);
        return RedirectToAction("Details", "Venues", new { id = pulse.VenueID });
    }
}