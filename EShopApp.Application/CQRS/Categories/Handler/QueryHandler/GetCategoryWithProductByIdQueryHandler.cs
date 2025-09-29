using EShopApp.Application.CQRS.Categories.Query.Request;
using EShopApp.Application.CQRS.Categories.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Handler.QueryHandler;

public class GetCategoryWithProductByIdQueryHandler : IRequestHandler<GetCategoryWithProductByIdQueryRequest, ResponseModel<GetCategoryWithProductByIdQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryWithProductByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<GetCategoryWithProductByIdQueryResponse>> Handle(GetCategoryWithProductByIdQueryRequest request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetCategoryWithProductById(request.Id);
        var response = new GetCategoryWithProductByIdQueryResponse()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            Products = category.Products.Select(p => new Product
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = category.Id,
            }).ToList()

        };
        return new ResponseModel<GetCategoryWithProductByIdQueryResponse>(response);
    }
}
