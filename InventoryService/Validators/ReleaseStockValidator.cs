using FluentValidation;
using InventoryService.DTOs.Request;

namespace InventoryService.Validators
{
    public class ReleaseStockValidator : AbstractValidator<ReleaseStockRequest>
    {
        public ReleaseStockValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0);

            RuleFor(x => x.Quantity)
                .GreaterThan(0);
        }
    }
}
