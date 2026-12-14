namespace Tambayan.Helpers;

public record AnimalAvatar(string Key, string Emoji, string Background, string Label);

// Used by the _Avatar partial to draw a profile picture
public class AvatarViewModel
{
    public string? AvatarUrl { get; set; }
    public int UserID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Size { get; set; } = 40;
}

public static class AvatarHelper
{
    public const string AnimalPrefix = "animal:";
    public const string PhotoFolder = "/uploads/avatars/";

    public static readonly IReadOnlyList<AnimalAvatar> Animals =
    [
        new("cat",     "\U0001F431", "#FFE3B3", "Cat"),
        new("dog",     "\U0001F436", "#F5D5C0", "Dog"),
        new("fox",     "\U0001F98A", "#FFD1B0", "Fox"),
        new("panda",   "\U0001F43C", "#E3E3E8", "Panda"),
        new("rabbit",  "\U0001F430", "#FFD6E0", "Rabbit"),
        new("bear",    "\U0001F43B", "#E8D2BD", "Bear"),
        new("frog",    "\U0001F438", "#CDEBC0", "Frog"),
        new("lion",    "\U0001F981", "#FFE9A8", "Lion"),
        new("penguin", "\U0001F427", "#CFE3F5", "Penguin"),
        new("owl",     "\U0001F989", "#E0D3F0", "Owl"),
        new("koala",   "\U0001F428", "#D9DEE5", "Koala"),
        new("tiger",   "\U0001F42F", "#FFDDA0", "Tiger")
    ];

    // True when the user uploaded their own picture
    public static bool IsPhoto(string? avatar)
        => !string.IsNullOrWhiteSpace(avatar) && avatar.StartsWith(PhotoFolder, StringComparison.Ordinal);

    // The animal to show: the one they picked, or a default based on their account number
    public static AnimalAvatar Animal(string? avatar, int userId)
    {
        if (avatar is not null && avatar.StartsWith(AnimalPrefix, StringComparison.Ordinal))
        {
            var key = avatar[AnimalPrefix.Length..];
            var picked = Animals.FirstOrDefault(a => a.Key == key);
            if (picked is not null) return picked;
        }

        return Animals[Math.Abs(userId) % Animals.Count];
    }

    public static string Initials(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "?";

        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var letters = parts.Length == 1
            ? parts[0][..1]
            : $"{parts[0][0]}{parts[^1][0]}";

        return letters.ToUpperInvariant();
    }

    public static string Stars(int rating)
    {
        rating = Math.Clamp(rating, 0, 5);
        return new string('\u2605', rating) + new string('\u2606', 5 - rating);
    }
}
