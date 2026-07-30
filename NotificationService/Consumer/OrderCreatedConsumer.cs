using MassTransit;
using NotificationService.Interfaces.Repositories;
using NotificationService.Interfaces.Services;
using NotificationService.Models;
using Shared.Contracts.Events;
using System.Text;

namespace NotificationService.Consumer
{
    public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly IEmailService _emailService;
        private readonly INotificationRepository _repository;
        private readonly ILogger<OrderCreatedConsumer> _logger;

        public OrderCreatedConsumer(
            IEmailService emailService,
            INotificationRepository repository,
            ILogger<OrderCreatedConsumer> logger)
        {
            _emailService = emailService;
            _repository = repository;
            _logger = logger;
        }

        public async Task Consume(
            ConsumeContext<OrderCreatedEvent> context)
        {
            try
            {
                // Get the event data sent by Order Service
                var message = context.Message;

                _logger.LogInformation(
                    "Processing OrderCreatedEvent for OrderId: {OrderId}",
                    message.OrderId);

                // Build the email body
                var body = new StringBuilder();

                body.AppendLine($"Hi {message.UserName},");
                body.AppendLine();
                body.AppendLine("Your order has been placed.");
                body.AppendLine();

                // Add all ordered items to the email
                foreach (var item in message.Items)
                {
                    body.AppendLine(
                        $"{item.ProductName} x {item.Quantity} - {item.UnitPrice:C}");
                }

                body.AppendLine();
                body.AppendLine($"Total : {message.TotalAmount:C}");
                body.AppendLine();
                body.AppendLine("Thank you for shopping with us.");

                // Send the order confirmation email
                await _emailService.SendAsync(
                    message.UserEmail,
                    "Order Confirmation",
                    body.ToString());

                _logger.LogInformation(
                    "Email sent successfully to {Email}",
                    message.UserEmail);

                // Save the notification in the database
                await _repository.AddAsync(
                    new Notification
                    {
                        UserId = message.UserId,
                        Email = message.UserEmail,
                        Subject = "Order Confirmation",
                        Message = body.ToString(),
                        IsSent = true
                    });

                // Commit changes to the database
                await _repository.SaveChangesAsync();

                _logger.LogInformation(
                    "Notification saved successfully for OrderId: {OrderId}",
                    message.OrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error processing OrderCreatedEvent.");

                // Rethrow so MassTransit can handle retries/error queue
                throw;
            }
        }
    }
}
