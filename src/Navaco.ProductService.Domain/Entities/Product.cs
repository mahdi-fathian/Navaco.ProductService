namespace Navaco.ProductService.Domain.Entities;

public class Product : Entity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Product() { } // For EF Core

    public Product(string name, string description, Money price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty", nameof(name));

        if (price.Amount < 0)
            throw new InvalidMoneyAmountException(price.Amount);

        if (stockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(stockQuantity));

        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;

        // Raise domain event
        AddDomainEvent(new ProductCreatedEvent(Id, Name));
    }

    public void UpdatePrice(Money newPrice)
    {
        if (newPrice.Amount < 0)
            throw new InvalidMoneyAmountException(newPrice.Amount);

        Price = newPrice;
        AddDomainEvent(new ProductPriceUpdatedEvent(Id, Price));
    }

    public void UpdateStock(int newQuantity)
    {
        if (newQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(newQuantity));

        StockQuantity = newQuantity;
    }

    public void Deactivate()
    {
        IsActive = false;
        AddDomainEvent(new ProductDeactivatedEvent(Id));
    }

    private void AddDomainEvent(IDomainEvent domainEvent)
    {
        // In a real implementation, this would be handled by the base Entity or Aggregate
        // For simplicity, we'll just raise it here
    }
}