using Discount.Grpc;

namespace Basket.API.Basket.StoreBasket;

public record StoreBasketCommand(ShoppingCart Cart) : ICommand<StoreBasketResult>;

public record StoreBasketResult(string UserName);

public class StoreBasketCommandValidator : AbstractValidator<StoreBasketCommand>
{
    public StoreBasketCommandValidator()
    {
        RuleFor(command => command.Cart)
            .NotNull().WithMessage("Shopping cart cannot be null");
        RuleFor(command => command.Cart.UserName)
            .NotEmpty().WithMessage("User Name is required");
        RuleFor(command => command.Cart.Items)
            .NotNull().WithMessage("Cart items cannot be null")
            .Must(items => items.Count > 0).WithMessage("Cart must contain at least one item");
    }
}

public class StoreBasketCommandHandler 
    (IBasketRepository repository, DiscountProtoService.DiscountProtoServiceClient discountProtoService)
    : IRequestHandler<StoreBasketCommand, StoreBasketResult>
{
    public async Task<StoreBasketResult> Handle(StoreBasketCommand command, CancellationToken cancellationToken)
    {
        // Communicate with Discount.Grpc and calculate lastest prices of products into sc
        await DeductDiscount(command.Cart, cancellationToken);

        await repository.StoreBasket(command.Cart, cancellationToken);

        return new StoreBasketResult(command.Cart.UserName);
    }

    private async Task DeductDiscount(ShoppingCart cart, CancellationToken cancellationToken)
    {
        foreach (var item in cart.Items)
        {
            var discountRequest = new GetDiscountRequest { ProductName = item.ProductName };
            var discountResponse = await discountProtoService.GetDiscountAsync(discountRequest, cancellationToken: cancellationToken);
            item.Price -= discountResponse.Amount;
        }
    }
}
