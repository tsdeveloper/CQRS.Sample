namespace CQRS.Sample.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Sku { get; private set; }
    public decimal Price { get; private set; }

    // Construtor privado para EF Core e um factory method para criação controlada
    private Product() { }

    public static Product Create(int id, string name, string sku, decimal price)
    {
        return new Product
        {
            Id = id,
            Name = name,
            Sku = sku,
            Price = price
        };
    }
    
    public void Update(string name, decimal price)
    {
        Name = name;
        Price = price;
    }   
}