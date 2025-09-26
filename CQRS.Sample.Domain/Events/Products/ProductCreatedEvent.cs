using CQRS.Sample.Domain.Entities;
using MediatR;

namespace CQRS.Sample.Domain.Events.Products;

public sealed record ProductCreatedEvent(Product Product) : INotification;