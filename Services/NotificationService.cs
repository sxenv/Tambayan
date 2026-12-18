using Tambayan.Data;
using Tambayan.Models;

namespace Tambayan.Services;

public class NotificationService(ApplicationDbContext context) : INotificationService
{
    public void Add(int userId, string type, string title, string message, string? link = null)
    {
        if (userId <= 0) return;

        context.Notifications.Add(new Notification
        {
            UserID = userId,
            Type = type,
            Title = Cut(title, 120),
            Message = Cut(message, 1000),
            Link = link is null ? null : Cut(link, 200),
            CreatedAt = DateTime.UtcNow
        });
    }

    private static string Cut(string value, int max) => value.Length <= max ? value : value[..max];
}
