using CQRS.Sample.Application.Services.Emails;
using CQRS.Sample.Domain.Events.Products;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CQRS.Sample.Application.Events.Products;

public class SendEmailOnProductCreatedHandler : INotificationHandler<ProductCreatedEvent>
{
    private readonly ILogger<SendEmailOnProductCreatedHandler> _logger;
    private readonly IEmailService _emailService;
    
    public SendEmailOnProductCreatedHandler(ILogger<SendEmailOnProductCreatedHandler> logger, IEmailService emailService)
    {
        _logger = logger;
        _emailService = emailService;
    }

    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"EMAIL: Product {notification.Product.Name} created");

        await _emailService.SendEmailAsync(to: "developer@dev.com", 
            subject: $"Product {notification.Product.Id}-{notification.Product.Name} created", 
            body: $"Product {notification.Product.Id}-{notification.Product.Name} Sku {notification.Product.Sku} created");
    }
}