namespace Tambayan.Services;

public interface INotificationService
{
    // Queues a notification on the current DbContext. It is NOT saved here:
    // the caller's SaveChangesAsync() saves it together with the admin's decision,
    // so a decision and its message can never get out of sync.
    void Add(int userId, string type, string title, string message, string? link = null);
}
