using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Tambayan.Helpers;

// Cleaning + checking for the text fields on the Register / Login forms.
public static class AccountInputRules
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 150;

    // Starts with a letter; then letters, accents, digits, spaces and ' . -
    private static readonly Regex NamePattern = new(@"^\p{L}[\p{L}\p{M}\p{N}'’.\- ]*$", RegexOptions.Compiled);
    private static readonly Regex ManySpaces = new(@"\s+", RegexOptions.Compiled);

    // "  Juan   Dela   Cruz " -> "Juan Dela Cruz"
    public static string NormalizeName(string? name) =>
        ManySpaces.Replace((name ?? string.Empty).Trim(), " ");

    // " Juan@Example.COM " -> "juan@example.com"
    public static string NormalizeEmail(string? email) =>
        (email ?? string.Empty).Trim().ToLowerInvariant();

    // Returns an error message, or null when the name is fine.
    public static string? ValidateName(string name)
    {
        if (name.Length < NameMinLength || name.Length > NameMaxLength)
            return $"Name must be between {NameMinLength} and {NameMaxLength} characters.";

        if (!NamePattern.IsMatch(name))
            return "Name must start with a letter and can only use letters, numbers, spaces, and the characters ' . -";

        return null;
    }

    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrEmpty(email) || email.Length > EmailMaxLength || email.Any(char.IsWhiteSpace))
            return false;

        try
        {
            var parsed = new MailAddress(email);
            if (!string.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase))
                return false;
        }
        catch (FormatException)
        {
            return false;
        }

        var domain = email[(email.LastIndexOf('@') + 1)..];
        return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.');
    }
}
