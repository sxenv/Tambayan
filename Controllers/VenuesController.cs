using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

public class VenuesController(ApplicationDbContext context, IWebHostEnvironment env) : Controller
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
            .Approved()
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

        // The same search box also looks up people by name (emails are never searched).
        var people = new List<PersonSearchResult>();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var personTerm = search.Trim();
            people = await context.Users
                .AsNoTracking()
                .Where(u => u.FullName.Contains(personTerm))
                .OrderBy(u => u.FullName)
                .Take(12)
                .Select(u => new PersonSearchResult
                {
                    UserID = u.UserID,
                    FullName = u.FullName,
                    AvatarUrl = u.AvatarUrl,
                    Country = u.Country,
                    ScoutPoints = u.ScoutPoints
                })
                .ToListAsync();
        }
        ViewBag.People = people;

        ViewData["CurrentSearch"] = search?.Trim() ?? string.Empty;
        ViewData["CurrentCategories"] = selectedCategories;
        ViewData["CurrentTags"] = selectedTags;
        ViewData["CurrentCategory"] = string.Join(",", selectedCategories);
        ViewData["CurrentTag"] = string.Join(",", selectedTags);
        ViewData["CurrentSort"] = normalizedSort;

        var venues = await query.ToListAsync();

        // Which spots the logged-in user already saved (the card button turns into "Saved")
        var currentUserId = User.GetUserId();
        ViewBag.SavedVenueIds = currentUserId > 0
            ? (await context.SpotLists
                .AsNoTracking()
                .Where(s => s.UserID == currentUserId)
                .Select(s => s.VenueID)
                .ToListAsync())
                .ToHashSet()
            : new HashSet<int>();

        return View(venues);
    }

    [HttpGet]
    public async Task<IActionResult> Explore()
    {
        // The Explore view reads these three lists from ViewData.
        ViewData["TopRatedSpots"] = await context.Venues
            .AsNoTracking()
            .Approved()
            .Include(v => v.Reviews)
            .Where(v => v.Reviews.Any())
            .OrderByDescending(v => v.Reviews.Average(r => r.Rating))
            .Take(6)
            .ToListAsync();

        ViewData["MaluwagRightNow"] = await context.Venues
            .AsNoTracking()
            .Approved()
            .Where(v => v.OfficialStatus == "Maluwag")
            .OrderByDescending(v => v.UpdatedAt)
            .Take(6)
            .ToListAsync();

        ViewData["RecentlyUpdated"] = await context.Venues
            .AsNoTracking()
            .Approved()
            .OrderByDescending(v => v.UpdatedAt)
            .Take(6)
            .ToListAsync();

        return View();
    }

    [HttpGet]
    public IActionResult Contribute()
    {
        return View();
    }


    // GET: /Venues/Create
    [HttpGet]
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Venues/Create
    // Regular users' places go to the admins first ("Pending"). Only admins publish directly.
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(Venue venue, IFormFile? photo)
    {
        var currentUserId = User.GetUserId();
        if (currentUserId <= 0)
            return Challenge();

        var now = DateTime.UtcNow;
        var isAdmin = User.IsInRole(Roles.Admin);

        // Set by the server so nobody can fake them from the form.
        // OwnerID is only "who added it" until an admin approves an ownership claim.
        venue.VenueID = 0;
        venue.OwnerID = currentUserId;
        venue.SubmittedByID = currentUserId;
        venue.SubmittedAt = now;
        venue.IsOwnerVerified = false;
        venue.OfficialStatusUpdatedAt = default;
        venue.ApprovalStatus = isAdmin ? SubmissionStatus.Approved : SubmissionStatus.Pending;
        venue.ReviewedAt = isAdmin ? now : null;
        venue.ReviewedByID = isAdmin ? currentUserId : null;
        venue.ReviewNote = null;

        ModelState.Remove(nameof(Venue.ApprovalStatus));
        ModelState.Remove(nameof(Venue.ReviewNote));
        ModelState.Remove(nameof(Venue.ImageFileName));
        venue.ImageFileName = null;

        // The photo is required when adding a place
        var photoError = await VenueImageStorage.ValidateAsync(photo);
        if (photoError is not null)
            ModelState.AddModelError("photo", photoError);

        if (!ModelState.IsValid)
            return View(venue);

        venue.UpdatedAt = now;
        venue.ImageFileName = await VenueImageStorage.SaveAsync(photo!, env);
        context.Venues.Add(venue);

        // Scouts get their +1 ScoutPoint when a place is approved (see PlaceSubmissionsController).
        // Admin posts are live immediately, so the point is given right away.
        if (isAdmin)
        {
            var submitter = await context.Users.FindAsync(currentUserId);
            if (submitter is not null)
                submitter.ScoutPoints += 1;
        }

        try
        {
            await context.SaveChangesAsync();
        }
        catch
        {
            VenueImageStorage.Delete(venue.ImageFileName, env);   // don't leave an orphan photo
            throw;
        }

        if (isAdmin)
        {
            TempData["ClaimMessage"] = "Place published.";
            return RedirectToAction(nameof(Details), new { id = venue.VenueID });
        }

        TempData["SubmissionMessage"] = "Thanks! Your place was submitted and is waiting for admin approval. We'll notify you once it's approved or rejected.";
        return RedirectToAction("Mine", "PlaceSubmissions");
    }

    // GET: Venues/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var venue = await context.Venues
            .AsNoTracking()
            .Include(v => v.CrowdPulses.OrderByDescending(p => p.CheckedInAt).Take(10))
            .Include(v => v.Reviews.OrderByDescending(r => r.VisitDate)).ThenInclude(r => r.User)
            .Include(v => v.Questions.OrderByDescending(q => q.QuestionID)).ThenInclude(q => q.AskedByUser)
            .FirstOrDefaultAsync(v => v.VenueID == id);

        if (venue is null)
            return NotFound();

        // Pending / rejected places are only visible to whoever submitted them and to admins
        if (!venue.IsApproved)
        {
            var viewerId = User.GetUserId();
            var canSee = User.IsInRole(Roles.Admin)
                         || (viewerId > 0 && (venue.SubmittedByID == viewerId || venue.OwnerID == viewerId));
            if (!canSee)
                return NotFound();
        }


        // Separate query so the "last hour" count isn't limited by the Take(10) above
        var cutoff = DateTime.UtcNow.AddMinutes(-60);
        var recentPulses = await context.Set<CrowdPulse>()
            .AsNoTracking()
            .Where(p => p.VenueID == venue.VenueID && p.CheckedInAt >= cutoff)
            .ToListAsync();

        ViewBag.Community = CommunityPulseSummary.Build(recentPulses);

        var userId = User.GetUserId();
        ViewBag.HasPendingClaim = userId > 0 && await context.Set<OwnershipClaim>()
            .AnyAsync(c => c.VenueID == venue.VenueID && c.UserID == userId && c.Status == "Pending");

        // Used to hide the "Bookmark This Spot" box once the spot is already saved
        ViewBag.IsSaved = userId > 0 && await context.SpotLists
            .AnyAsync(s => s.UserID == userId && s.VenueID == venue.VenueID);

        return View(venue);
    }

    // GET: Venues/Edit/5  (verified owner only)
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var venue = await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueID == id);
        if (venue is null)
            return NotFound();

        if (!venue.IsVerifiedOwner(User.GetUserId()))
            return Forbid();

        return View(venue);
    }

    // POST: Venues/Edit/5
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Edit(int id, Venue venue, IFormFile? photo)
    {
        if (id != venue.VenueID) return BadRequest();
        var existingVenue = await context.Venues.FindAsync(id);
        if (existingVenue is null)
            return NotFound();

        if (!existingVenue.IsVerifiedOwner(User.GetUserId()))
            return Forbid();

        // Photo is optional when editing; if one is sent it must be valid
        var hasNewPhoto = photo is { Length: > 0 };
        if (hasNewPhoto)
        {
            var photoError = await VenueImageStorage.ValidateAsync(photo);
            if (photoError is not null)
                ModelState.AddModelError("photo", photoError);
        }

        ModelState.Remove(nameof(Venue.ImageFileName));
        if (!ModelState.IsValid)
        {
            venue.ImageFileName = existingVenue.ImageFileName;   // so the page can still show the current photo
            return View(venue);
        }

        existingVenue.VenueName = venue.VenueName;
        existingVenue.Category = venue.Category;
        existingVenue.Address = venue.Address;

        // Only restamp the time when the status really changes
        if (existingVenue.OfficialStatus != venue.OfficialStatus)
        {
            existingVenue.OfficialStatus = venue.OfficialStatus;
            existingVenue.OfficialStatusUpdatedAt = DateTime.UtcNow;
        }

        existingVenue.VibeTags = venue.VibeTags;
        existingVenue.UpdatedAt = DateTime.UtcNow;

        string? oldImage = null;
        if (hasNewPhoto)
        {
            oldImage = existingVenue.ImageFileName;
            existingVenue.ImageFileName = await VenueImageStorage.SaveAsync(photo!, env);
        }

        await context.SaveChangesAsync();
        VenueImageStorage.Delete(oldImage, env);   // remove the replaced photo
        return RedirectToAction(nameof(Index));
    }

    // POST: Venues/UpdateStatus  (verified owner's official crowd status)
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string officialStatus)
    {
        if (!CrowdLevels.All.Contains(officialStatus))
            return BadRequest();

        var venue = await context.Venues.FindAsync(id);
        if (venue is null)
            return NotFound();

        if (!venue.IsVerifiedOwner(User.GetUserId()))
            return Forbid();

        venue.OfficialStatus = officialStatus;
        venue.OfficialStatusUpdatedAt = DateTime.UtcNow;
        venue.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = venue.VenueID });
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var venue = await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueID == id);
        if (venue is null)
            return NotFound();

        if (!venue.IsVerifiedOwner(User.GetUserId()))
            return Forbid();

        return View(venue);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var venue = await context.Venues.FindAsync(id);
        if (venue is null)
            return NotFound();

        if (!venue.IsVerifiedOwner(User.GetUserId()))
            return Forbid();

        context.Venues.Remove(venue);
        await context.SaveChangesAsync();
        VenueImageStorage.Delete(venue.ImageFileName, env);
        return RedirectToAction(nameof(Index));
    }
}