using CQRS.Sample.Application.Shared;
using CQRS.Sample.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Sample.Application.Queries.Products;


public sealed class GetProductsQueryHandle : IRequestHandler<GetProductsQuery, Either<ProductResponse, Error>>
{
    private readonly IApplicationDbContext _context;

    public GetProductsQueryHandle(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Either<List<ProductResponse>, Error>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Where(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return new Error("Product.NotFound", $"Product Id {request.Id} not found");
        }
        
        var response = new ProductResponse(product.Id, product.Name, product.Sku, product.Price);
        return response;
    }
}