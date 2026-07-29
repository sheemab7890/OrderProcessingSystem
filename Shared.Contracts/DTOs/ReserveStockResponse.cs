using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.DTOs
{
    public class ReserveStockResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public int AvailableStock { get; set; }
    }
}
