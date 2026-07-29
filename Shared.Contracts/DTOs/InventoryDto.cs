using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.DTOs
{
    public class InventoryDto
    {
        public int ProductId { get; set; }

        public int AvailableStock { get; set; }

        public int ReservedStock { get; set; }
    }
}
