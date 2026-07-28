using FluentValidation;
using InventoryService.DTOs.Request;

namespace InventoryService.Validators
{
    public class ReserveStockValidator : AbstractValidator<ReserveStockRequest>
    {
        public ReserveStockValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0);

            RuleFor(x => x.Quantity)
                .GreaterThan(0);
        }
    }
}
