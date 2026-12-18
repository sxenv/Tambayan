namespace Tambayan.Helpers;

public static class VenueImageStorage
{
    public const long MaxBytes = 5 * 1024 * 1024;   // 5 MB
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    // Public folder, so the browser can show the photos
    private static string Folder(IWebHostEnvironment env) =>
        Path.Combine(env.WebRootPath, "uploads", "venues");

    // Returns an error message, or null when the photo is fine
    public static async Task<string?> ValidateAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return "Please add a photo of the place.";
        if (file.Length > MaxBytes)
            return "The photo is too large. Maximum size is 5 MB.";

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return "The photo must be a JPG, PNG or WEBP image.";

        // Check the real header bytes so a renamed file can't pass as an image
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAtLeastAsync(header.AsMemory(), header.Length, throwOnEndOfStream: false);

        var looksReal = ext switch
        {
            ".jpg" or ".jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => read >= 4 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
            ".webp" => read >= 12
                       && header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                       && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P',
            _ => false
        };

        return looksReal ? null : "That file isn't a real JPG, PNG or WEBP image.";
    }

    // Saves with a random name (the user's file name is never used) and returns that name
    public static async Task<string> SaveAsync(IFormFile file, IWebHostEnvironment env)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var name = $"{Guid.NewGuid():N}{ext}";

        Directory.CreateDirectory(Folder(env));
        await using var fs = new FileStream(Path.Combine(Folder(env), name), FileMode.CreateNew);
        await file.CopyToAsync(fs);
        return name;
    }

    public static void Delete(string? fileName, IWebHostEnvironment env)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return;
        var path = Path.Combine(Folder(env), Path.GetFileName(fileName));
        if (File.Exists(path)) File.Delete(path);
    }
}
