using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Tambayan.Data;
using Tambayan.Helpers;
using Tambayan.Models;
using Tambayan.Services;

namespace Tambayan.Controllers;

public class AccountController(ApplicationDbContext context, ILoginAttemptTracker attempts) : Controller
{
    private static readonly PasswordHasher<User> Hasher = new();

    // Used so a login for an email that doesn't exist takes about as long as a real one
    // (stops people from discovering which emails are registered by timing the response).
    private static readonly User DummyUser = new();
    private static readonly string DummyHash = Hasher.HashPassword(DummyUser, "not-a-real-password-for-timing-only");

    // ------------------------------------------------------------------ LOGIN

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Venues");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        // Clean the email (trim + lowercase), then re-run the attribute checks on the clean value
        model.Email = AccountInputRules.NormalizeEmail(model.Email);
        ModelState.Clear();
        TryValidateModel(model);

        if (FieldIsValid(nameof(model.Email)) && !AccountInputRules.IsValidEmail(model.Email))
            ModelState.AddModelError(nameof(model.Email), "Enter a valid email address, like name@example.com.");

        if (!ModelState.IsValid)
            return View(model);

        var key = $"{model.Email}|{HttpContext.Connection.RemoteIpAddress}";

        if (attempts.IsLockedOut(key, out var retryAfter))
        {
            var minutes = (int)Math.Ceiling(retryAfter.TotalMinutes);
            ModelState.AddModelError(string.Empty,
                $"Too many failed log in attempts. Please wait about {minutes} minute{(minutes == 1 ? "" : "s")} and try again.");
            return View(model);
        }

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

        var result = user is null
            ? Hasher.VerifyHashedPassword(DummyUser, DummyHash, model.Password) // wasted on purpose, see above
            : Hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

        if (user is null || result == PasswordVerificationResult.Failed)
        {
            var left = attempts.RegisterFailure(key);

            // Same message whether the email or the password was wrong (doesn't reveal which)
            ModelState.AddModelError(string.Empty, "Incorrect email or password. Please check them and try again.");

            // Our sign up rules don't allow spaces, so a leading/trailing space is almost always a typo
            if (model.Password != model.Password.Trim())
                ModelState.AddModelError(nameof(model.Password),
                    "Your password starts or ends with a space. Remove it and try again.");

            if (left == 0)
                ModelState.AddModelError(string.Empty,
                    "Too many failed attempts. Log in is locked for 15 minutes.");
            else if (left <= 2)
                ModelState.AddModelError(string.Empty,
                    $"You have {left} more attempt{(left == 1 ? "" : "s")} before log in is locked for 15 minutes.");

            model.Password = string.Empty;
            return View(model);
        }

        attempts.Reset(key);

        // Upgrade the stored hash if ASP.NET's hashing settings have improved since it was saved
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = Hasher.HashPassword(user, model.Password);
            await context.SaveChangesAsync();
        }

        await SignInUserAsync(user, model.RememberMe);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Venues");
    }

    // --------------------------------------------------------------- REGISTER

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Venues");

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        // Clean the text fields, then re-run the attribute checks on the clean values.
        // (The password is NEVER trimmed: spaces in it are reported as errors instead.)
        model.FullName = AccountInputRules.NormalizeName(model.FullName);
        model.Email = AccountInputRules.NormalizeEmail(model.Email);
        ModelState.Clear();
        TryValidateModel(model);

        if (FieldIsValid(nameof(model.FullName)))
        {
            var nameError = AccountInputRules.ValidateName(model.FullName);
            if (nameError is not null)
                ModelState.AddModelError(nameof(model.FullName), nameError);
        }

        if (FieldIsValid(nameof(model.Email)) && !AccountInputRules.IsValidEmail(model.Email))
            ModelState.AddModelError(nameof(model.Email), "Enter a valid email address, like name@example.com.");

        if (FieldIsValid(nameof(model.Password)))
        {
            foreach (var problem in PasswordPolicy.Validate(model.Password, model.Email, model.FullName))
                ModelState.AddModelError(nameof(model.Password), problem);
        }

        if (!ModelState.IsValid)
            return ReturnRegisterWithErrors(model);

        if (await context.Users.AnyAsync(u => u.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email),
                "An account with this email already exists. Try logging in instead.");
            return ReturnRegisterWithErrors(model);
        }

        var user = new User
        {
            FullName = model.FullName,
            Email = model.Email,
            Role = Roles.Visitor,   // public sign up can never create an Owner/Admin
            ScoutPoints = 0,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = Hasher.HashPassword(user, model.Password);

        context.Users.Add(user);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Two people signing up with the same email at the same moment: the unique index stops the second one
            if (await context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError(nameof(model.Email),
                    "An account with this email already exists. Try logging in instead.");
                return ReturnRegisterWithErrors(model);
            }
            throw;
        }

        await SignInUserAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Venues");
    }

    // ----------------------------------------------------------------- OTHERS

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    // ---------------------------------------------------------------- HELPERS

    private bool FieldIsValid(string key) =>
        !ModelState.TryGetValue(key, out var entry) || entry is null || entry.Errors.Count == 0;

    private ViewResult ReturnRegisterWithErrors(RegisterViewModel model)
    {
        // Never send passwords back to the browser
        model.Password = string.Empty;
        model.ConfirmPassword = string.Empty;
        return View(model);
    }

    private async Task SignInUserAsync(User user, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var properties = new AuthenticationProperties { IsPersistent = isPersistent };
        if (isPersistent)
            properties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            properties);
    }
}
