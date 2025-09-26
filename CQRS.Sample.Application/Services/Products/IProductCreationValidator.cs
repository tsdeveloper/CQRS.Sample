using CQRS.Sample.Application.Commands.Products;
using CQRS.Sample.Application.Shared;

namespace CQRS.Sample.Application.Services.Products;

public interface IProductCreationValidator
{
    Task<Either<Success, Error>> ValidateAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken);
}