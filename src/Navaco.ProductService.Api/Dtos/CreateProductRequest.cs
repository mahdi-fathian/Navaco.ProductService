namespace Navaco.ProductService.Api.DTOs;

public record CreateProductRequest(string Name, string Description, decimal Price);