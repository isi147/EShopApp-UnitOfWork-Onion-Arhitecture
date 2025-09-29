using EShopApp.Application.CQRS.Products.Query.Request;
using EShopApp.Application.CQRS.Products.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Products.Handler.QueryHandler;

public class GetAllProductQueryHandler : IRequestHandler<GetAllProductQueryRequest, Pagination<GetAllProductQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllProductQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pagination<GetAllProductQueryResponse>> Handle(GetAllProductQueryRequest request, CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.Products.GetAllAsync();
        var totalCount = products.Count;
        var items = products.Skip((request.Page - 1) * request.Size).Take(request.Size).
            Select(p => new GetAllProductQueryResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = p.CategoryId,
            }).ToList();
        var response = new Pagination<GetAllProductQueryResponse>(items, totalCount, request.Page, request.Size);
        return response;
    }
}
