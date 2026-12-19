using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Tambayan.Models;

namespace Tambayan.Services;

// Makes and checks the secure link tokens used by "Forgot password".
//
// No database table / migration needed: the token is encrypted + signed by ASP.NET Data Protection,
// expires on its own, and contains a fingerprint of the user's CURRENT password hash.
// Once the password is changed the fingerprint no longer matches, so a link can only be used once.
public interface IPasswordResetTokenService
{
    string Create(User user);

    // Returns the user id inside a valid, unexpired token (or null). Caller must still call Matches().
    int? ReadUserId(string? token);

    // True if the token was issued for this user's current password (i.e. not used yet).
    bool Matches(string? token, User user);
}

public class PasswordResetTokenService(IDataProtectionProvider provider) : IPasswordResetTokenService
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    private readonly ITimeLimitedDataProtector _protector =
        provider.CreateProtector("Tambayan.PasswordReset.v1").ToTimeLimitedDataProtector();

    public string Create(User user) =>
        _protector.Protect($"{user.UserID}|{Fingerprint(user)}", Lifetime);

    public int? ReadUserId(string? token) => Read(token)?.UserId;

    public bool Matches(string? token, User user)
    {
        var data = Read(token);
        return data is not null
            && data.Value.UserId == user.UserID
            && CryptographicOperations.FixedTimeEquals(
                   Encoding.UTF8.GetBytes(data.Value.Fingerprint),
                   Encoding.UTF8.GetBytes(Fingerprint(user)));
    }

    private (int UserId, string Fingerprint)? Read(string? token)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > 1000)
            return null;

        try
        {
            var parts = _protector.Unprotect(token).Split('|', 2);
            return parts.Length == 2 && int.TryParse(parts[0], out var id) ? (id, parts[1]) : null;
        }
        catch (CryptographicException)
        {
            return null; // expired, tampered with, or made by a different app/key
        }
    }

    private static string Fingerprint(User user) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(user.PasswordHash)))[..32];
}
