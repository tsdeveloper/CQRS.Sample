using CQRS.Sample.Application.Shared;
using MediatR;

namespace CQRS.Sample.Application.Commands.Products;

public sealed record CreateProductCommand(
    string Name,
    string Sku,
    decimal Price) : IRequest<Either<Guid, Error>>;