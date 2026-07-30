using NotificationService.Models;

namespace NotificationService.Interfaces.Repositories
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);

        Task SaveChangesAsync();
    }
}
