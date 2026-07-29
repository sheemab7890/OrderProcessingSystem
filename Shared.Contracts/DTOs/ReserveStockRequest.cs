using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.DTOs
{
    public class ReserveStockRequest
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
