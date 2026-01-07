using MediatR;
using Microsoft.AspNetCore.Mvc;
using Navaco.ProductService.Api.DTOs;
using Navaco.ProductService.Application.Commands.CreateProduct;
using Navaco.ProductService.Application.Queries.GetProductById;

namespace Navaco.ProductService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
    {
        var command = new CreateProductCommand(request.Name, request.Description, request.Price);
        var productId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetProductById), new { id = productId }, new { Id = productId });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(Guid id)
    {
        var query = new GetProductByIdQuery(id);
        var product = await _mediator.Send(query);
        if (product == null)
        {
            return NotFound();
        }
        var response = new ProductResponse(product.Id, product.Name, product.Description, product.Price.Amount, product.CreatedAt);
        return Ok(response);
    }
}