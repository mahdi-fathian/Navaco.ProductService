namespace Navaco.ProductService.Application.Common;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}