using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

public class VenuesController(ApplicationDbContext context) : Controller
{
    // ... Index, Details, Create ...

    // GET: /Venues or /Venues/Index
    public async Task<IActionResult> Index(string? search, string? category)
    {
        var query = context.Venues.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(v =>
                v.VenueName.Contains(term) ||
                v.Address.Contains(term) ||
                (v.VibeTags != null && v.VibeTags.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(v => v.Category == category);
        }

        ViewData["CurrentSearch"] = search;
        ViewData["CurrentCategory"] = category;

        var venues = await query
            .OrderByDescending(v => v.UpdatedAt)
            .ToListAsync();

        return View(venues);
    }

    // GET: /Venues/Create
    [HttpGet]
    [Authorize(Roles = "VenueOwner")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Venues/Create
    [HttpPost]
    [Authorize(Roles = "VenueOwner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Venue venue)
    {
        var currentUserId = User.GetUserId();
        venue.OwnerID = currentUserId > 0 ? currentUserId : 1;

        if (!ModelState.IsValid)
            return View(venue);

        venue.UpdatedAt = DateTime.UtcNow;
        context.Venues.Add(venue);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "VenueOwner")]
    public async Task<IActionResult> Edit(int id)
    {
        var venue = await context.Venues.FindAsync(id);
        if (venue is null)
            return NotFound();

        if (venue.OwnerID != User.GetUserId())
            return Forbid();

        return View(venue);
    }

    // GET: Venues/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var venue = await context.Venues
            .AsNoTracking()
            .Include(v => v.CrowdPulses.OrderByDescending(p => p.CheckedInAt).Take(10))
            .Include(v => v.Reviews.OrderByDescending(r => r.VisitDate))
            .Include(v => v.Questions.OrderByDescending(q => q.QuestionID))
            .FirstOrDefaultAsync(v => v.VenueID == id);

        return venue is null ? NotFound() : View(venue);
    }

    [HttpPost]
    [Authorize(Roles = "VenueOwner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Venue venue)
    {
        if (id != venue.VenueID)
            return BadRequest();

        var existingVenue = await context.Venues.FindAsync(id);
        if (existingVenue is null)
            return NotFound();

        if (existingVenue.OwnerID != User.GetUserId())
            return Forbid();

        if (!ModelState.IsValid)
            return View(venue);

        existingVenue.VenueName = venue.VenueName;
        existingVenue.Category = venue.Category;
        existingVenue.Address = venue.Address;
        existingVenue.OfficialStatus = venue.OfficialStatus;
        existingVenue.VibeTags = venue.VibeTags;
        existingVenue.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "VenueOwner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string officialStatus)
    {
        var venue = await context.Venues.FindAsync(id);
        if (venue is null)
            return NotFound();

        if (venue.OwnerID != User.GetUserId())
            return Forbid();

        venue.OfficialStatus = officialStatus;
        venue.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = venue.VenueID });
    }

    [Authorize(Roles = "VenueOwner")]
    public async Task<IActionResult> Delete(int id)
    {
        var venue = await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueID == id);
        if (venue is null)
            return NotFound();

        if (venue.OwnerID != User.GetUserId())
            return Forbid();

        return View(venue);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "VenueOwner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var venue = await context.Venues.FindAsync(id);
        if (venue is null)
            return NotFound();

        if (venue.OwnerID != User.GetUserId())
            return Forbid();

        context.Venues.Remove(venue);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}