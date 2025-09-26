using CQRS.Sample.Application.Shared;
using MediatR;

namespace CQRS.Sample.Application.Queries.Products;

public sealed record ProductResponse(Guid Id, string Name, string Sku, decimal Price);

public sealed record GetProductByIdQuery(Guid Id) : IRequest<Either<ProductResponse, Error>>;