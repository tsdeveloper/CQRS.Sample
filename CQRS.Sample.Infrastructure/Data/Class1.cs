using CQRS.Sample.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Sample.Infrastructure.Data;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}