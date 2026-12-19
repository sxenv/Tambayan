namespace Tambayan.Models;

// One person shown in the "People" section of the spot search results.
public class PersonSearchResult
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Country { get; set; }
    public int ScoutPoints { get; set; }
}
