using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;
using Tambayan.Services;

namespace Tambayan.Controllers;

// "Forgot password" flow:  /PasswordReset/Forgot  ->  email with link  ->  /PasswordReset/Reset?token=...
public class PasswordResetController(
    ApplicationDbContext context,
    IPasswordResetTokenService tokens,
    IPasswordResetEmailSender emailSender,
    ILoginAttemptTracker attempts,
    IConfiguration configuration,
    IWebHostEnvironment env,
    ILogger<PasswordResetController> logger) : Controller
{
    private static readonly PasswordHasher<User> Hasher = new();

    // ----------------------------------------------------------------- FORGOT

    [HttpGet]
    public IActionResult Forgot()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Venues");

        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Forgot(ForgotPasswordViewModel model)
    {
        model.Email = AccountInputRules.NormalizeEmail(model.Email);
        ModelState.Clear();
        TryValidateModel(model);

        if (FieldIsValid(nameof(model.Email)) && !AccountInputRules.IsValidEmail(model.Email))
            ModelState.AddModelError(nameof(model.Email), "Enter a valid email address, like name@example.com.");

        if (!ModelState.IsValid)
            return View(model);

        // Limit requests (5 per 15 minutes) per email and per email+IP, so nobody can spam an inbox.
        var ipKey = $"forgot:{model.Email}|{HttpContext.Connection.RemoteIpAddress}";
        var emailKey = $"forgot:{model.Email}";
        if (attempts.IsLockedOut(ipKey, out var retryAfter) || attempts.IsLockedOut(emailKey, out retryAfter))
        {
            var minutes = (int)Math.Ceiling(retryAfter.TotalMinutes);
            ModelState.AddModelError(string.Empty,
                $"Too many reset requests. Please wait about {minutes} minute{(minutes == 1 ? "" : "s")} and try again.");
            return View(model);
        }
        attempts.RegisterFailure(ipKey);
        attempts.RegisterFailure(emailKey);

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

        if (user is not null)
        {
            var link = BuildResetLink(tokens.Create(user));
            var toEmail = user.Email;
            var toName = user.FullName;

            // Sent in the background so the response takes the same time whether or not the email exists
            // (otherwise response timing would reveal which emails are registered).
            _ = Task.Run(async () =>
            {
                try { await emailSender.SendAsync(toEmail, toName, link); }
                catch (Exception ex) { logger.LogError(ex, "Could not send password reset email to {Email}", toEmail); }
            });

            // Local testing helper: with no SMTP set up, show the link on the next page (Development only).
            if (env.IsDevelopment() && !emailSender.IsConfigured)
                TempData["DevResetLink"] = link;
        }

        // Same answer whether or not the email exists.
        return RedirectToAction(nameof(ForgotConfirmation));
    }

    [HttpGet]
    public IActionResult ForgotConfirmation() => View();

    // ------------------------------------------------------------------ RESET

    [HttpGet]
    public async Task<IActionResult> Reset(string? token)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Venues");

        if (await FindUserForTokenAsync(token) is null)
            return View("InvalidLink");

        return View(new ResetPasswordViewModel { Token = token! });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reset(ResetPasswordViewModel model)
    {
        var user = await FindUserForTokenAsync(model.Token);
        if (user is null)
            return View("InvalidLink");

        if (FieldIsValid(nameof(model.Password)))
        {
            foreach (var problem in PasswordPolicy.Validate(model.Password, user.Email, user.FullName))
                ModelState.AddModelError(nameof(model.Password), problem);
        }

        if (FieldIsValid(nameof(model.Password)) &&
            Hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) != PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(nameof(model.Password), "Choose a password you haven't used before on this account.");
        }

        if (!ModelState.IsValid)
        {
            model.Password = string.Empty;
            model.ConfirmPassword = string.Empty;
            return View(model);
        }

        user.PasswordHash = Hasher.HashPassword(user, model.Password);
        await context.SaveChangesAsync();   // the old link stops working here (the password hash changed)

        // Clear any login lock for this person so they can sign in right away
        attempts.Reset($"{user.Email}|{HttpContext.Connection.RemoteIpAddress}");

        TempData["StatusMessage"] = "Your password was changed. You can log in now.";
        return RedirectToAction("Login", "Account");
    }

    // ---------------------------------------------------------------- HELPERS

    private async Task<User?> FindUserForTokenAsync(string? token)
    {
        var userId = tokens.ReadUserId(token);
        if (userId is null) return null;

        var user = await context.Users.FirstOrDefaultAsync(u => u.UserID == userId.Value);
        return user is not null && tokens.Matches(token, user) ? user : null;
    }

    // Optional setting "PasswordReset:BaseUrl" (e.g. "https://tambayan.example.com") makes sure emailed links
    // always point at your real site and can't be changed by a forged Host header.
    private string BuildResetLink(string token)
    {
        var path = Url.Action(nameof(Reset), "PasswordReset", new { token }) ?? "/PasswordReset/Reset";
        var baseUrl = configuration["PasswordReset:BaseUrl"]?.TrimEnd('/');

        return string.IsNullOrWhiteSpace(baseUrl)
            ? $"{Request.Scheme}://{Request.Host}{path}"
            : $"{baseUrl}{path}";
    }

    private bool FieldIsValid(string key) =>
        !ModelState.TryGetValue(key, out var entry) || entry is null || entry.Errors.Count == 0;
}
