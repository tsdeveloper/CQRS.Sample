using CQRS.Sample.Domain.Events.Products;
using MediatR;

namespace CQRS.Sample.Application.Events.Products;

public class UpdateStockOnProductCreatedHandler: INotificationHandler<ProductCreatedEvent>
{
    public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"STOCK: Giving off stock to product {notification.Product.Name}");
        
        return Task.CompletedTask;
    }
    
}