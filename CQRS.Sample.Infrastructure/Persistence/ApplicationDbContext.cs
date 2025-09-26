using CQRS.Sample.Domain.Entities;
using CQRS.Sample.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Sample.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options) { }
    
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Product>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.Name).HasMaxLength(100).IsRequired();
            b.HasIndex(p => p.Sku).IsUnique();
        });
    }
}