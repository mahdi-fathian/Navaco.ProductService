namespace Navaco.ProductService.Domain.Exceptions;

public class InvalidMoneyAmountException : DomainException
{
    public InvalidMoneyAmountException(decimal amount)
        : base($"Invalid money amount: {amount}. Amount must be non-negative.") { }
}