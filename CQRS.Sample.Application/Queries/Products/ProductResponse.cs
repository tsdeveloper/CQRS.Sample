namespace CQRS.Sample.Application.Queries.Products;

public sealed record ProductResponse(int Id, string Name, string Sku, decimal Price);