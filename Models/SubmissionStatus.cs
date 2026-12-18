namespace Tambayan.Models;

// Used for places that users add. (Ownership claims keep their own "Pending/Approved/Rejected" strings.)
public static class SubmissionStatus
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
}
