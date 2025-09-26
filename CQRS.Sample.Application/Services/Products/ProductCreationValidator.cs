using CQRS.Sample.Application.Commands.Products;
using CQRS.Sample.Application.Shared;
using CQRS.Sample.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Sample.Application.Services.Products;

public class ProductCreationValidator : IProductCreationValidator
{
    private readonly IApplicationDbContext _context;

    public ProductCreationValidator(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Either<Success, Error>> ValidateAsync(CreateProductCommand command, CancellationToken cancellationToken)
    {
        if (command.Price <= 0)
        {
            return new Error("Product.InvalidPrice", "Price should be positive");
        }

        if (string.IsNullOrWhiteSpace(command.Sku))
        {
            return new Error("Product.InvalidSku", "Sku should not be empty");
        }
        
        if (await _context.Products.AnyAsync(p => p.Sku.Equals(command.Sku), cancellationToken))
        {
            return new Error("Product.SkuAlreadyExists", $"Sku with name {command.Sku} already exists");
        }
        
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            return new Error("Product.InvalidName", "Name should not be empty");
        }

        return Success.Instance;
    }
}