using DefineClientClean.Enums;
using FluentValidation;

namespace DefineClientClean.Application.Commands.Orders.PlaceOrder;

public class PlaceOrderCommandValidator
    : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.OrderType)
            .Must(x => x == OrderType.Market || x == OrderType.Limit)
            .WithMessage("OrderType must be Buy (1) or Sell (2).");

        RuleFor(x => x.LimitPrice)
            .GreaterThan(0)
            .When(x => x.LimitPrice.HasValue)
            .WithMessage("LimitPrice must be greater than 0.");
    }
}