namespace Navaco.ProductService.Domain.Exceptions;

public class CurrencyMismatchException : DomainException
{
    public CurrencyMismatchException(string currency1, string currency2)
        : base($"Currency mismatch: {currency1} and {currency2}. Operations require the same currency.") { }
}