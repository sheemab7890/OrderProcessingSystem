using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.Events
{
    public record OrderCreatedEvent
(
    int OrderId,

    int UserId,

    string UserName,

    string UserEmail,

    int ProductId,

    string ProductName,

    int Quantity,

    decimal TotalAmount,

    DateTime CreatedAt
);
}
