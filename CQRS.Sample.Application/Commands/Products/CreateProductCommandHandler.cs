using System.Threading;
using System.Threading.Tasks;
using CQRS.Sample.Application.Queries.Products;
using CQRS.Sample.Application.Services.Products;
using CQRS.Sample.Application.Shared;
using CQRS.Sample.Domain.Entities;
using CQRS.Sample.Infrastructure.Data;
using MediatR;

namespace CQRS.Sample.Application.Commands.Products;

internal sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Either<int, Error>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMediator _sender;
    private readonly IProductCreationValidator _validator;
    public CreateProductCommandHandler(IApplicationDbContext context, IMediator sender, IProductCreationValidator validator)
    {
        _context = context;
        _sender = sender;
        _validator = validator;
    }

    public async Task<Either<int, Error>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        return await validationResult.MatchAsync<Either<int, Error>>(
            async success =>
            {
                var maxProductId = await _sender.Send(new GetTotalProductQuery(), cancellationToken);

                maxProductId += 1;
            
                var product = Product.Create(maxProductId, request.Name, request.Sku, request.Price);

                await _context.Products.AddAsync(product, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            
                return product.Id;
            },
            error => Task.FromResult<Either<int, Error>>(error));
    }
}