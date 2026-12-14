using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

[Authorize]
public class VenueQuestionsController(ApplicationDbContext context, IWebHostEnvironment env) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Create(VenueQuestion question, IFormFile? questionPhoto)
    {
        question.AskedByUserID = User.GetUserId();

        if (!ModelState.IsValid)
            return RedirectToAction("Details", "Venues", new { id = question.VenueID });

        if (questionPhoto is { Length: > 0 })
        {
            var savedUrl = await ImageUploadHelper.SaveImageAsync(questionPhoto, env.WebRootPath, "qa");
            if (savedUrl is null)
            {
                TempData["UploadError"] = "Invalid image. Please upload a JPG, PNG, GIF, or WEBP under 5 MB.";
                return RedirectToAction("Details", "Venues", new { id = question.VenueID });
            }
            question.QuestionImageUrl = savedUrl;
        }

        context.VenueQuestions.Add(question);
        await context.SaveChangesAsync();
        return RedirectToAction("Details", "Venues", new { id = question.VenueID });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Answer(int id, string answerText, IFormFile? answerPhoto)
    {
        var question = await context.VenueQuestions.FindAsync(id);
        if (question is null)
            return NotFound();

        if (!string.IsNullOrWhiteSpace(answerText))
        {
            if (answerPhoto is { Length: > 0 })
            {
                var savedUrl = await ImageUploadHelper.SaveImageAsync(answerPhoto, env.WebRootPath, "qa");
                if (savedUrl is null)
                {
                    TempData["UploadError"] = "Invalid image. Please upload a JPG, PNG, GIF, or WEBP under 5 MB.";
                    return RedirectToAction("Details", "Venues", new { id = question.VenueID });
                }
                question.AnswerImageUrl = savedUrl;
            }

            var wasUnanswered = string.IsNullOrWhiteSpace(question.AnswerText);

            question.AnswerText = answerText.Trim();
            question.AnsweredAt = DateTime.UtcNow;

            if (wasUnanswered)
            {
                var responderId = User.GetUserId();
                var responder = await context.Users.FindAsync(responderId);
                if (responder is not null)
                {
                    responder.ScoutPoints += 1;
                }
            }

            await context.SaveChangesAsync();
        }

        return RedirectToAction("Details", "Venues", new { id = question.VenueID });
    }
}