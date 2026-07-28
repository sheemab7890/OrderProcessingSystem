using FluentValidation;
using InventoryService.DTOs.Request;

namespace InventoryService.Validators
{
    public class CreateInventoryValidator : AbstractValidator<CreateInventoryRequest>
    {
        public CreateInventoryValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0);

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0);
        }
    }
}
