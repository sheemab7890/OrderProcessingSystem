using FluentValidation;
using OrderService.DTOs.Request;

namespace OrderService.Validators
{
    public class PlaceOrderValidator : AbstractValidator<PlaceOrderRequest>
    {
        public PlaceOrderValidator()
        {
            RuleFor(x => x.Items)
                .NotEmpty();

            RuleForEach(x => x.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(x => x.ProductId)
                        .GreaterThan(0);

                    item.RuleFor(x => x.Quantity)
                        .GreaterThan(0);
                });
        }
    }
}
