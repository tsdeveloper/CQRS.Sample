using CQRS.Sample.Application.Shared;
using CQRS.Sample.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Sample.Application.Queries.Products;

public sealed class GetTotalProductQueryHandler : IRequestHandler<GetTotalProductQuery, int>
{
    private readonly IApplicationDbContext _context;

    public GetTotalProductQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(GetTotalProductQuery request, CancellationToken cancellationToken)
    {
        if (await _context.Products.AnyAsync())
        return await _context.Products.MaxAsync(p => p.Id, cancellationToken);

        return 0;
    }
}