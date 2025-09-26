using CQRS.Sample.Application.Shared;
using MediatR;

namespace CQRS.Sample.Application.Queries.Products;


public sealed record GetProductsQuery(int Id) : IRequest<Either<ProductResponse, Error>>;