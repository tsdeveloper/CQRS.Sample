using CQRS.Sample.Application.Shared;
using CQRS.Sample.Domain.Entities;
using CQRS.Sample.Infrastructure.Data;
using MediatR;

namespace CQRS.Sample.Application.Commands.Products;

internal sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Either<Guid, Error>>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Either<Guid, Error>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (request.Price <= 0)
        {
            return new Error("Product.InvalidPrice", "Price should be positive");
        }
        
        var product = Product.Create(request.Name, request.Sku, request.Price);

        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        
        return product.Id;
    }
}