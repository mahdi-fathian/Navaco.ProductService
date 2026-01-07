using MediatR;
using Microsoft.AspNetCore.Mvc;
using Navaco.ProductService.Application.Commands.CreateProduct;
using Navaco.ProductService.Application.Queries.GetProductById;
using Navaco.ProductService.Api.Dtos.Requests;
using Navaco.ProductService.Api.Dtos.Responses;

namespace Navaco.ProductService.Api.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Currency = request.Currency
        };

        var result = await _mediator.Send(command, cancellationToken);

        var response = new ApiResponse<CreateProductResponse>
        {
            Success = true,
            Data = new CreateProductResponse { ProductId = result.ProductId },
            Message = "Product created successfully"
        };

        return CreatedAtAction(nameof(GetProductById), new { id = result.ProductId }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProductById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery { ProductId = id };
        var product = await _mediator.Send(query, cancellationToken);

        var response = new ApiResponse<ProductDto>
        {
            Success = true,
            Data = product,
            Message = "Product retrieved successfully"
        };

        return Ok(response);
    }
}