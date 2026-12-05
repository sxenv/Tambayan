using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Models;

namespace Tambayan.Services;

public class VenuePulseService(ApplicationDbContext context) : IVenuePulseService
{
    public async Task<string> GetEffectiveCrowdStatusAsync(int venueId)
    {
        var latestPulse = await context.CrowdPulses
            .AsNoTracking()
            .Where(p => p.VenueID == venueId)
            .OrderByDescending(p => p.CheckedInAt)
            .FirstOrDefaultAsync();

        if (latestPulse is not null && latestPulse.CheckedInAt >= DateTime.UtcNow.AddMinutes(-30))
        {
            return latestPulse.CrowdLevel;
        }

        var venue = await context.Venues
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VenueID == venueId);

        return venue?.OfficialStatus ?? "Maluwag";
    }

    public async Task RecordPulseAsync(CrowdPulse pulse)
    {
        pulse.CheckedInAt = DateTime.UtcNow;
        context.CrowdPulses.Add(pulse);

        var user = await context.Users.FindAsync(pulse.UserID);
        if (user is not null)
        {
            user.ScoutPoints += 1;
        }

        await context.SaveChangesAsync();
    }
}