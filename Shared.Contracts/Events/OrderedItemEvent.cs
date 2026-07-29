

namespace Shared.Contracts.Events
{
    public record OrderedItemEvent(
       int ProductId,
       string ProductName,
       int Quantity,
       decimal UnitPrice
   );
}
