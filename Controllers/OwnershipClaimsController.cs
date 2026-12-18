using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;
using Tambayan.Services;

namespace Tambayan.Controllers;

[Authorize]
public class OwnershipClaimsController(ApplicationDbContext context, IWebHostEnvironment env, INotificationService notifications) : Controller
{
    private const long MaxProofBytes = 5 * 1024 * 1024;   // 5 MB
    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

    public static readonly string[] ProofTypes =
    [
        "Business Permit (Mayor's Permit)",
        "DTI Registration",
        "SEC Registration",
        "BIR Certificate of Registration",
        "Lease Contract / Land Title",
        "Other Proof of Ownership"
    ];

    // Proofs are stored OUTSIDE wwwroot so nobody can open them by URL
    private string ProofFolder => Path.Combine(env.ContentRootPath, "App_Data", "claims");

    // ---------- Owner: submit a claim ----------

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Create(int venueId)
    {
        var venue = await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueID == venueId);
        if (venue is null || !venue.IsApproved) return NotFound();

        if (venue.IsOwnerVerified)
        {
            TempData["ClaimMessage"] = "This place already has a verified owner.";
            return RedirectToAction("Details", "Venues", new { id = venueId });
        }

        if (await HasPendingClaim(venueId, User.GetUserId()))
        {
            TempData["ClaimMessage"] = "You already have a pending claim for this place.";
            return RedirectToAction(nameof(Mine));
        }

        ViewBag.ProofTypes = ProofTypes;
        return View(venue);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(int venueId, string? businessName, string? proofType, string? notes, IFormFile? proof)
    {
        var venue = await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueID == venueId);
        if (venue is null || !venue.IsApproved) return NotFound();

        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        if (venue.IsOwnerVerified)
        {
            TempData["ClaimMessage"] = "This place already has a verified owner.";
            return RedirectToAction("Details", "Venues", new { id = venueId });
        }

        if (await HasPendingClaim(venueId, userId))
        {
            TempData["ClaimMessage"] = "You already have a pending claim for this place.";
            return RedirectToAction(nameof(Mine));
        }

        businessName = businessName?.Trim();
        notes = notes?.Trim();

        if (string.IsNullOrWhiteSpace(businessName) || businessName.Length > 150)
            ModelState.AddModelError(string.Empty, "Enter your business name (up to 150 characters).");

        if (proofType is null || !ProofTypes.Contains(proofType))
            ModelState.AddModelError(string.Empty, "Choose the type of proof you are uploading.");

        if (notes is { Length: > 500 })
            ModelState.AddModelError(string.Empty, "Notes can be up to 500 characters.");

        var ext = string.Empty;
        if (proof is null || proof.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Please attach your proof of ownership.");
        }
        else if (proof.Length > MaxProofBytes)
        {
            ModelState.AddModelError(string.Empty, "The file is too large. Maximum size is 5 MB.");
        }
        else
        {
            ext = Path.GetExtension(proof.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext) || !await HasValidSignature(proof, ext))
                ModelState.AddModelError(string.Empty, "The proof must be a real PDF, JPG or PNG file.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.ProofTypes = ProofTypes;
            ViewBag.BusinessName = businessName;
            ViewBag.ProofType = proofType;
            ViewBag.Notes = notes;
            return View(venue);
        }

        // Random file name: the user's file name is never used as a path
        var storedName = $"{Guid.NewGuid():N}{ext}";
        Directory.CreateDirectory(ProofFolder);
        var fullPath = Path.Combine(ProofFolder, storedName);

        await using (var fs = new FileStream(fullPath, FileMode.CreateNew))
        {
            await proof!.CopyToAsync(fs);
        }

        var originalName = Path.GetFileName(proof!.FileName);
        if (originalName.Length > 200) originalName = originalName[^200..];

        try
        {
            context.Set<OwnershipClaim>().Add(new OwnershipClaim
            {
                VenueID = venueId,
                UserID = userId,
                BusinessName = businessName!,
                ProofType = proofType!,
                ProofFileName = storedName,
                OriginalFileName = originalName,
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes,
                Status = "Pending",
                SubmittedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
        catch
        {
            System.IO.File.Delete(fullPath);   // don't leave an orphan file
            throw;
        }

        TempData["ClaimMessage"] = "Claim submitted. An admin will review your proof.";
        return RedirectToAction("Details", "Venues", new { id = venueId });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Mine()
    {
        var userId = User.GetUserId();
        var claims = await context.Set<OwnershipClaim>()
            .AsNoTracking()
            .Include(c => c.Venue)
            .Where(c => c.UserID == userId)
            .OrderByDescending(c => c.SubmittedAt)
            .ToListAsync();
        return View(claims);
    }

    // ---------- Admin: review claims ----------

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Review()
    {
        var pending = await context.Set<OwnershipClaim>()
            .AsNoTracking()
            .Include(c => c.Venue)
            .Where(c => c.Status == "Pending")
            .OrderBy(c => c.SubmittedAt)
            .ToListAsync();

        var userIds = pending.Select(c => c.UserID).Distinct().ToList();
        var users = await context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.UserID))
            .ToDictionaryAsync(u => u.UserID);

        var rows = pending.Select(c => new ClaimReviewRow
        {
            Claim = c,
            ClaimantName = users.TryGetValue(c.UserID, out var u) ? u.FullName : "(unknown user)",
            ClaimantEmail = users.TryGetValue(c.UserID, out var u2) ? u2.Email : ""
        }).ToList();

        return View(rows);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Approve(int id)
    {
        var claim = await context.Set<OwnershipClaim>()
            .Include(c => c.Venue)
            .FirstOrDefaultAsync(c => c.ClaimID == id);
        if (claim is null || claim.Venue is null) return NotFound();

        if (claim.Status != "Pending")
        {
            TempData["ReviewMessage"] = "That claim was already reviewed.";
            return RedirectToAction(nameof(Review));
        }

        if (claim.Venue.IsOwnerVerified)
        {
            TempData["ReviewMessage"] = "This place already has a verified owner.";
            return RedirectToAction(nameof(Review));
        }

        var now = DateTime.UtcNow;
        var reviewerId = User.GetUserId();

        claim.Status = "Approved";
        claim.ReviewedAt = now;
        claim.ReviewedByID = reviewerId;

        claim.Venue.OwnerID = claim.UserID;
        claim.Venue.IsOwnerVerified = true;
        claim.Venue.OfficialStatusUpdatedAt = default;   // owner hasn't posted a status yet
        claim.Venue.UpdatedAt = now;

        notifications.Add(
            claim.UserID,
            NotificationTypes.ClaimApproved,
            "Ownership claim approved",
            $"You're now the verified owner of \"{claim.Venue.VenueName}\". You can edit the listing and post its official crowd status.",
            Url.Action("Details", "Venues", new { id = claim.VenueID }));

        // Any other pending claims for the same place are closed
        var others = await context.Set<OwnershipClaim>()
            .Where(c => c.VenueID == claim.VenueID && c.ClaimID != id && c.Status == "Pending")
            .ToListAsync();
        foreach (var other in others)
        {
            other.Status = "Rejected";
            other.ReviewedAt = now;
            other.ReviewedByID = reviewerId;
            other.ReviewNote = "Another ownership claim for this place was approved.";

            notifications.Add(
                other.UserID,
                NotificationTypes.ClaimRejected,
                "Ownership claim not approved",
                $"Your claim for \"{claim.Venue.VenueName}\" was closed. Reason from the admin: {other.ReviewNote}",
                Url.Action("Mine", "OwnershipClaims"));
        }

        await context.SaveChangesAsync();
        TempData["ReviewMessage"] = $"Approved. {claim.Venue.VenueName} now has a verified owner.";
        return RedirectToAction(nameof(Review));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Reject(int id, string? reviewNote)
    {
        var claim = await context.Set<OwnershipClaim>()
            .Include(c => c.Venue)
            .FirstOrDefaultAsync(c => c.ClaimID == id);
        if (claim is null) return NotFound();

        if (claim.Status != "Pending")
        {
            TempData["ReviewMessage"] = "That claim was already reviewed.";
            return RedirectToAction(nameof(Review));
        }

        reviewNote = reviewNote?.Trim();
        if (string.IsNullOrWhiteSpace(reviewNote))
        {
            TempData["ReviewMessage"] = "Please write a reason so the claimant knows what to fix.";
            return RedirectToAction(nameof(Review));
        }
        if (reviewNote.Length > 500) reviewNote = reviewNote[..500];

        claim.Status = "Rejected";
        claim.ReviewedAt = DateTime.UtcNow;
        claim.ReviewedByID = User.GetUserId();
        claim.ReviewNote = reviewNote;

        notifications.Add(
            claim.UserID,
            NotificationTypes.ClaimRejected,
            "Ownership claim rejected",
            $"Your claim for \"{claim.Venue?.VenueName ?? "this place"}\" was rejected. Reason from the admin: {reviewNote} You can submit a new claim with clearer proof.",
            Url.Action("Mine", "OwnershipClaims"));

        await context.SaveChangesAsync();
        TempData["ReviewMessage"] = "Claim rejected and the claimant was notified.";
        return RedirectToAction(nameof(Review));
    }

    // ---------- Proof file: only the claimant or an admin can open it ----------

    [HttpGet]
    public async Task<IActionResult> Proof(int id)
    {
        var claim = await context.Set<OwnershipClaim>().AsNoTracking().FirstOrDefaultAsync(c => c.ClaimID == id);
        if (claim is null) return NotFound();

        if (!User.IsInRole(Roles.Admin) && claim.UserID != User.GetUserId())
            return Forbid();

        var path = Path.Combine(ProofFolder, Path.GetFileName(claim.ProofFileName));
        if (!System.IO.File.Exists(path)) return NotFound();

        var contentType = Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream"
        };

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(path, contentType);
    }

    // ---------- helpers ----------

    private Task<bool> HasPendingClaim(int venueId, int userId) =>
        context.Set<OwnershipClaim>()
            .AnyAsync(c => c.VenueID == venueId && c.UserID == userId && c.Status == "Pending");

    // Checks the first bytes so a renamed .exe can't pass as a PDF
    private static async Task<bool> HasValidSignature(IFormFile file, string ext)
    {
        var header = new byte[8];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length));
        if (read < 4) return false;

        return ext switch
        {
            ".pdf" => header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46,
            ".png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            _ => false
        };
    }
}