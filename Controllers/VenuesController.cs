using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

public class VenuesController(ApplicationDbContext context) : Controller
{
    // GET: /Venues or /Venues/Index
    public async Task<IActionResult> Index(
        string? search,
        List<string>? categories,
        List<string>? tags,
        string? category,
        string? tag,
        string? sort)
    {
        var selectedCategories = (categories ?? [])
            .SelectMany(c => (c ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (selectedCategories.Count == 0 && !string.IsNullOrWhiteSpace(category))
        {
            selectedCategories = category
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        var selectedTags = (tags ?? [])
            .SelectMany(t => (t ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Select(t => t.TrimStart('#'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (selectedTags.Count == 0 && !string.IsNullOrWhiteSpace(tag))
        {
            selectedTags = tag
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(t => t.TrimStart('#'))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        var query = context.Venues
            .AsNoTracking()
            .Include(v => v.Reviews)
            .Include(v => v.CrowdPulses)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(v =>
                v.VenueName.Contains(term) ||
                v.Address.Contains(term) ||
                (v.VibeTags != null && v.VibeTags.Contains(term)));
        }

        if (selectedCategories.Count > 0)
        {
            query = query.Where(v => selectedCategories.Contains(v.Category));
        }

        if (selectedTags.Count > 0)
        {
            foreach (var selectedTag in selectedTags)
            {
                var tagFilter = selectedTag;
                query = query.Where(v => v.VibeTags != null && v.VibeTags.Contains(tagFilter));
            }
        }

        var normalizedSort = sort?.Trim() ?? "recent";
        query = normalizedSort switch
        {
            "rating" => query.OrderByDescending(v => v.Reviews.Any() ? v.Reviews.Average(r => r.Rating) : 0),
            "maluwag" => query.OrderBy(v => v.OfficialStatus == "Maluwag" ? 0 : v.OfficialStatus == "Moderate" ? 1 : 2),
            "name" => query.OrderBy(v => v.VenueName),
            _ => query.OrderByDescending(v => v.UpdatedAt)
        };

        ViewData["CurrentSearch"] = search?.Trim() ?? string.Empty;
        ViewData["CurrentCategories"] = selectedCategories;
        ViewData["CurrentTags"] = selectedTags;
        ViewData["CurrentCategory"] = string.Join(",", selectedCategories);
        ViewData["CurrentTag"] = string.Join(",", selectedTags);
        ViewData["CurrentSort"] = normalizedSort;

        var venues = await query.ToListAsync();
        return View(venues);
    }

    // GET: /Venues/Explore
    public async Task<IActionResult> Explore()
    {
        var allVenues = await context.Venues
            .AsNoTracking()
            .Include(v => v.Reviews)
            .Include(v => v.CrowdPulses)
            .ToListAsync();

        ViewData["TopRatedSpots"] = allVenues
            .Where(v => v.Reviews is { Count: > 0 })
            .OrderByDescending(v => v.Reviews!.Average(r => r.Rating))
            .ThenByDescending(v => v.Reviews!.Count)
            .Take(6)
            .ToList();

        ViewData["MaluwagRightNow"] = allVenues
            .Where(v => string.Equals(v.OfficialStatus, "Maluwag", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(v => v.UpdatedAt)
            .Take(6)
            .ToList();

        ViewData["RecentlyUpdated"] = allVenues
            .OrderByDescending(v => v.UpdatedAt)
            .Take(6)
            .ToList();

        return View();
    }

    // GET: /Venues/Contribute
    public IActionResult Contribute()
    {
        return View();
    }

    // GET: /Venues/Create
    [HttpGet]
    [Authorize(Roles = "Visitor,VenueOwner")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Venues/Create
    [HttpPost]
    [Authorize(Roles = "Visitor,VenueOwner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Venue venue)
    {
        var currentUserId = User.GetUserId();
        venue.OwnerID = currentUserId > 0 ? currentUserId : 1;
        if (!ModelState.IsValid) return View(venue);
        venue.UpdatedAt = DateTime.UtcNow;
        context.Venues.Add(venue);
        if (User.IsInRole("Visitor") && currentUserId > 0)
        {
            var submitter = await context.Users.FindAsync(currentUserId);
            if (submitter is not null)
            {
                submitter.ScoutPoints += 1;
            }
        }
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Venues/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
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
        if (id != venue.VenueID) return BadRequest();
        var existingVenue = await context.Venues.FindAsync(id);
        if (existingVenue is null) return NotFound();
        if (existingVenue.OwnerID != User.GetUserId()) return Forbid();
        if (!ModelState.IsValid) return View(venue);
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
        if (venue is null) return NotFound();
        if (venue.OwnerID != User.GetUserId()) return Forbid();
        venue.OfficialStatus = officialStatus;
        venue.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = venue.VenueID });
    }

    [Authorize(Roles = "VenueOwner")]
    public async Task<IActionResult> Delete(int id)
    {
        var venue = await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueID == id);
        if (venue is null) return NotFound();
        if (venue.OwnerID != User.GetUserId()) return Forbid();
        return View(venue);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "VenueOwner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var venue = await context.Venues.FindAsync(id);
        if (venue is null) return NotFound();
        if (venue.OwnerID != User.GetUserId()) return Forbid();
        context.Venues.Remove(venue);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}