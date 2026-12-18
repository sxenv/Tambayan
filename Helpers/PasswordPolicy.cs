using System.Text.RegularExpressions;

namespace Tambayan.Helpers;

// One place that defines what a "strong" password is.
// The browser checklist in wwwroot/js/auth.js mirrors these rules for live feedback,
// but this class is the real gatekeeper (the server never trusts the browser).
public static class PasswordPolicy
{
    public const int MinLength = 10;
    public const int MaxLength = 64;

    // Very common words/patterns. A password that CONTAINS one of these is rejected.
    // (Also sent to the browser so the live checklist uses the same list.)
    public static readonly string[] BannedWords =
    [
        "password", "passw0rd", "qwerty", "letmein", "welcome", "iloveyou",
        "admin", "tambayan", "dragon", "monkey", "football", "abc123", "123123"
    ];

    private static readonly Regex NonAlphanumeric = new(@"[^\p{L}\p{N}]+", RegexOptions.Compiled);

    // Returns every problem found (empty list = password is acceptable).
    public static List<string> Validate(string? password, string? email = null, string? fullName = null)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(password))
        {
            errors.Add("Please create a password.");
            return errors;
        }

        // Spaces: leading/trailing first (the most common copy-paste mistake)
        if (password != password.Trim())
            errors.Add("Your password starts or ends with a space. Remove the extra space.");
        else if (password.Any(char.IsWhiteSpace))
            errors.Add("Remove all spaces. The password can't contain any.");

        if (password.Length < MinLength || password.Length > MaxLength)
            errors.Add($"Use {MinLength} to {MaxLength} characters (yours has {password.Length}).");

        if (!password.Any(char.IsUpper))
            errors.Add("Add at least one uppercase letter (A-Z).");

        if (!password.Any(char.IsLower))
            errors.Add("Add at least one lowercase letter (a-z).");

        if (!password.Any(char.IsDigit))
            errors.Add("Add at least one number (0-9).");

        if (!password.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)))
            errors.Add("Add at least one symbol, like ! @ # $ % & *.");

        if (HasRepeatedRun(password, 3))
            errors.Add("Avoid repeating the same character 3 or more times in a row (like \"aaa\").");

        if (HasSequentialRun(password, 4))
            errors.Add("Avoid simple sequences like 1234 or abcd.");

        var lower = password.ToLowerInvariant();

        if (PersonalTokens(email, fullName).Any(t => lower.Contains(t)))
            errors.Add("Don't include your name or email in your password.");

        if (BannedWords.Any(w => lower.Contains(w)))
            errors.Add("That password contains a very common word or pattern. Pick something less predictable.");

        return errors;
    }

    // Same character repeated `length` or more times in a row
    private static bool HasRepeatedRun(string s, int length)
    {
        var run = 1;
        for (var i = 1; i < s.Length; i++)
        {
            run = s[i] == s[i - 1] ? run + 1 : 1;
            if (run >= length) return true;
        }
        return false;
    }

    // Ascending or descending run of letters/digits (1234, 4321, abcd, dcba)
    private static bool HasSequentialRun(string s, int length)
    {
        var lower = s.ToLowerInvariant();
        var run = 1;
        var dir = 0;
        for (var i = 1; i < lower.Length; i++)
        {
            var a = lower[i - 1];
            var b = lower[i];
            var d = b - a;
            if ((d == 1 || d == -1) && IsAsciiAlnum(a) && IsAsciiAlnum(b))
            {
                if (d == dir) run++;
                else { dir = d; run = 2; }
                if (run >= length) return true;
            }
            else
            {
                dir = 0;
                run = 1;
            }
        }
        return false;
    }

    private static bool IsAsciiAlnum(char c) =>
        (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');

    // Pieces of the person's name / email (3+ chars) that must not appear in the password
    private static HashSet<string> PersonalTokens(string? email, string? fullName)
    {
        var tokens = new HashSet<string>();
        var name = (fullName ?? string.Empty).ToLowerInvariant();
        var local = (email ?? string.Empty).ToLowerInvariant().Split('@')[0];

        foreach (var source in new[] { name, local })
            foreach (var piece in NonAlphanumeric.Split(source))
                if (piece.Length >= 3) tokens.Add(piece);

        if (local.Length >= 3) tokens.Add(local);
        return tokens;
    }
}
