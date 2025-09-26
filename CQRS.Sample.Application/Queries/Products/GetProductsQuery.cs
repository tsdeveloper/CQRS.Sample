using System.Collections.Generic;
using CQRS.Sample.Application.Shared;
using MediatR;

namespace CQRS.Sample.Application.Queries.Products;

public sealed record GetProductsQuery(int? Id, string? Name, string? Sku) : IRequest<Either<List<ProductResponse>, Error>>;
