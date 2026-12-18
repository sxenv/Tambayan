using Tambayan.Models;

namespace Tambayan.Helpers;

public static class VenueQueryExtensions
{
    // Only places an admin has approved. Use this on every public listing/lookup.
    public static IQueryable<Venue> Approved(this IQueryable<Venue> query) =>
        query.Where(v => v.ApprovalStatus == SubmissionStatus.Approved);
}
