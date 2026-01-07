using MediatR;
using Navaco.ProductService.Application.Common;
using Navaco.ProductService.Domain.Entities;
using Navaco.ProductService.Domain.Exceptions;
using Navaco.ProductService.Domain.Interfaces;

namespace Navaco.ProductService.Application.Commands.UpdateProduct;

public class UpdateProductHandler : ICommandHandler<UpdateProductCommand>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null)
        {
            throw new ProductNotFoundException(request.Id);
        }

        product.UpdateDetails(request.Name, request.Description, new Money(request.Price, request.Currency));

        await _productRepository.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}