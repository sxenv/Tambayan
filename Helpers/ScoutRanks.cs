namespace Tambayan.Helpers;

// One badge on the contribution ladder.
public record ScoutRank(string Name, int MinPoints, string Emoji, string Color, string Tagline);

// Rank ladder based on ScoutPoints. Change thresholds or names here only.
public static class ScoutRanks
{
    public static readonly IReadOnlyList<ScoutRank> All =
    [
        new("Scout",              0,   "\U0001F9ED", "#88b59c", "Every legend starts by exploring."),
        new("Regular Spotter",    50,  "\U0001F50D", "#0e7a6b", "You always know what\u2019s going on."),
        new("Neighborhood Guide", 100, "\U0001F5FA\uFE0F", "#006d3e", "People ask you where to go."),
        new("Local Insider",      200, "\U0001F511", "#d99a00", "You know the hidden gems."),
        new("Tambayan Legend",    500, "\U0001F451", "#f2002d", "The neighborhood\u2019s top contributor.")
    ];

    public static int IndexFor(int points)
    {
        var index = 0;
        for (var i = 0; i < All.Count; i++)
            if (points >= All[i].MinPoints) index = i;
        return index;
    }

    public static ScoutRank For(int points) => All[IndexFor(points)];

    // null when the person is already at the top rank.
    public static ScoutRank? NextAfter(int points)
    {
        var next = IndexFor(points) + 1;
        return next < All.Count ? All[next] : null;
    }

    // 0-100 progress toward the next rank (100 at the top).
    public static int ProgressPercent(int points)
    {
        var current = For(points);
        var next = NextAfter(points);
        if (next is null) return 100;
        return (int)Math.Round((points - current.MinPoints) * 100.0 / (next.MinPoints - current.MinPoints));
    }
}
