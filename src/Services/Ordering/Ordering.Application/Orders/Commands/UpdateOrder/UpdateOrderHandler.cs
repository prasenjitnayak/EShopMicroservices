using Ordering.Application.Dtos;

namespace Ordering.Application.Orders.Commands.UpdateOrder;

public class UpdateOrderHandler (IApplicationDbContext dbContext)
    : ICommandHandler<UpdateOrderCommand, UpdateOrderResult>
{
    public async Task<UpdateOrderResult> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        //Update Order entity from command object
        //save to database
        //return result

        var orderId = OrderId.Of(command.Order.Id);
        //var order = await dbContext.Orders
        //                .FindAsync([orderId], cancellationToken);

        var order = await dbContext.Orders
                                .Include(o => o.OrderItems)
                                .SingleOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order is null)
        {
            throw new OrderNotFoundException(command.Order.Id);
        }

        UpdateOrderWithNewValue(order, command.Order);

        dbContext.Orders.Update(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateOrderResult(true);
    }

    private void UpdateOrderWithNewValue(Order order, OrderDto updateOrderDto)
    {
        var updatedShippingAddress = Address.Of(
                updateOrderDto.ShippingAddress.FirstName,
                updateOrderDto.ShippingAddress.LastName,    
                updateOrderDto.ShippingAddress.EmailAddress,
                updateOrderDto.ShippingAddress.AddressLine,
                updateOrderDto.ShippingAddress.Country,
                updateOrderDto.ShippingAddress.State,
                updateOrderDto.ShippingAddress.ZipCode
            );    

        var updatedBillingAddress = Address.Of(
                updateOrderDto.BillingAddress.FirstName,
                updateOrderDto.BillingAddress.LastName,    
                updateOrderDto.BillingAddress.EmailAddress,
                updateOrderDto.BillingAddress.AddressLine,
                updateOrderDto.BillingAddress.Country,
                updateOrderDto.BillingAddress.State,
                updateOrderDto.BillingAddress.ZipCode
            );

        var updatedPayment = Payment.Of(
                updateOrderDto.Payment.CardName,
                updateOrderDto.Payment.CardNumber,
                updateOrderDto.Payment.Expiration,
                updateOrderDto.Payment.Cvv,
                updateOrderDto.Payment.PaymentMethod
            );

        foreach (var itemDto in updateOrderDto.OrderItems)
        {
            var existingItem = order.OrderItems.FirstOrDefault(oi => oi.ProductId == ProductId.Of(itemDto.ProductId));
            if (existingItem != null)
            {
                existingItem.Update(
                    quantity: itemDto.Quantity,
                    price: itemDto.Price
                );
            }
            else
            {
                order.Add(
                    productId: ProductId.Of(itemDto.ProductId),
                    quantity: itemDto.Quantity,
                    price: itemDto.Price
                );
            }
        }

        order.Update(
                orderName: OrderName.Of(updateOrderDto.OrderName),
                shippingAddress: updatedShippingAddress,
                billingAddress: updatedBillingAddress,
                payment: updatedPayment,
                status: updateOrderDto.Status
            );
    }
}
