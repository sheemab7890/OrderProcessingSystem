using NotificationService.Data;
using NotificationService.Interfaces.Repositories;
using NotificationService.Models;

namespace NotificationService.Repositories
{
    public class NotificationRepository
     : INotificationRepository
    {
        private readonly NotificationDbContext _context;

        public NotificationRepository(
            NotificationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
