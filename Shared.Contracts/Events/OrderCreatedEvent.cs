
namespace Shared.Contracts.Events
{
    public record OrderCreatedEvent(
    int OrderId,
    int UserId,
    string UserName,
    string UserEmail,
    decimal TotalAmount,
    List<OrderedItemEvent> Items,
    DateTime OrderedAt
    );
}
