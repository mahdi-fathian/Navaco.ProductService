using Navaco.ProductService.Application.Common;

namespace Navaco.ProductService.Application.Queries.GetProductById;

public class GetProductByIdQuery : IQuery<ProductDto>
{
    public Guid ProductId { get; set; }
}