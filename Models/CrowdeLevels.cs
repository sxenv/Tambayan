namespace Tambayan.Models;

public static class CrowdLevels
{
    // ordered from emptiest to fullest
    public static readonly string[] All = { "Maluwag", "Moderate", "Full" };

    public static int Score(string? level) => Array.IndexOf(All, level) + 1; // 0 = unknown

    public static string FromScore(double s) =>
        All[Math.Clamp((int)Math.Round(s), 1, All.Length) - 1];
}

public static class TimeAgo
{
    public static string From(DateTime utc)
    {
        var span = DateTime.UtcNow - utc;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} hr ago";
        return $"{(int)span.TotalDays} day(s) ago";
    }
}

public class CommunityPulseSummary
{
    public string? Level { get; set; }
    public int Count { get; set; }
    public DateTime? LastCheckInAt { get; set; }

    public static CommunityPulseSummary Build(IEnumerable<CrowdPulse> pulses)
    {
        var cutoff = DateTime.UtcNow.AddMinutes(-60);   // only the last hour
        var fresh = pulses.Where(p => p.CheckedInAt >= cutoff).ToList();

        var summary = new CommunityPulseSummary { Count = fresh.Count };
        if (fresh.Count > 0)
        {
            summary.Level = CrowdLevels.FromScore(fresh.Average(p => CrowdLevels.Score(p.CrowdLevel)));
            summary.LastCheckInAt = fresh.Max(p => p.CheckedInAt);
        }
        return summary;
    }
}