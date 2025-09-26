using CQRS.Sample.Application.Shared;
using CQRS.Sample.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Sample.Application.Queries.Products;

internal sealed class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Either<ProductResponse, Error>>
{
    private readonly IApplicationDbContext _context;

    public GetProductByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Either<ProductResponse, Error>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return new Error("Product.NotFound", $"Product Id {request.Id} not found");
        }
        
        var response = new ProductResponse(product.Id, product.Name, product.Sku, product.Price);
        return response;
    }
}