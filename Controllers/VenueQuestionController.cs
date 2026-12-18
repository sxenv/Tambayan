using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;

namespace Tambayan.Controllers;

[Authorize]
public class VenueQuestionsController(ApplicationDbContext context) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VenueQuestion question)
    {
        if (!await context.Venues.AnyAsync(v => v.VenueID == question.VenueID && v.ApprovalStatus == SubmissionStatus.Approved))
            return NotFound();

        question.AskedByUserID = User.GetUserId();

        if (!ModelState.IsValid)
            return RedirectToAction("Details", "Venues", new { id = question.VenueID });

        context.VenueQuestions.Add(question);
        await context.SaveChangesAsync();
        return RedirectToAction("Details", "Venues", new { id = question.VenueID });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Answer(int id, string answerText)
    {
        var question = await context.VenueQuestions.FindAsync(id);
        if (question is null)
            return NotFound();

        if (!string.IsNullOrWhiteSpace(answerText))
        {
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