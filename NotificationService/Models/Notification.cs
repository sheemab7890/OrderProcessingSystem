namespace NotificationService.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public bool IsSent { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
