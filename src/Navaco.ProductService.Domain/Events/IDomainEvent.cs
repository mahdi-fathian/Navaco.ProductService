namespace Navaco.ProductService.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}