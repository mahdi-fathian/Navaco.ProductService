using Navaco.ProductService.Application.Common;

namespace Navaco.ProductService.Application.Commands.UpdateProduct;

public class UpdateProductCommand : ICommand
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
}