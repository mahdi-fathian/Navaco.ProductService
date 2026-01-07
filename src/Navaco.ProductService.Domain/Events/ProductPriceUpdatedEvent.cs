namespace Navaco.ProductService.Domain.Events;

public record ProductPriceUpdatedEvent(Guid ProductId, Money NewPrice) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}