using CQRS.Sample.Application.Shared;
using MediatR;

namespace CQRS.Sample.Application.Queries.Products;

public sealed record ProductResponse(int Id, string Name, string Sku, decimal Price);

public sealed record GetProductByIdQuery(int Id) : IRequest<Either<ProductResponse, Error>>;