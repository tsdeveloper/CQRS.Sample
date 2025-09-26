using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CQRS.Sample.Application.Shared;
using CQRS.Sample.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Sample.Application.Queries.Products;

public sealed class GetProductsQueryHandle : IRequestHandler<GetProductsQuery, Either<List<ProductResponse>, Error>>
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
            .Where(p => 
               (request.Id == null || p.Id == request.Id) &&
               (string.IsNullOrWhiteSpace(request.Name) || p.Name.Contains(request.Name)) &&
               (string.IsNullOrWhiteSpace(request.Sku) || p.Sku.Contains(request.Sku))
               )
            .ToListAsync(cancellationToken);

        if (!products.Any())
        {
            return new Error("NotFound", "No products found with the specified criteria.");
        }
        
        var response = products.Select(p => new ProductResponse(p.Id, p.Name, p.Sku, p.Price)).ToList();
        
        return response;
    }
}