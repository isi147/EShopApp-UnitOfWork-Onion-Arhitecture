using EShopApp.Application.CQRS.Categories.Query.Request;
using EShopApp.Application.CQRS.Categories.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Handler.QueryHandler;

public class GetAllCategoryQueryHandler : IRequestHandler<GetAllCategoryQueryRequest, Pagination<GetAllCategoryQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllCategoryQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pagination<GetAllCategoryQueryResponse>> Handle(GetAllCategoryQueryRequest request, CancellationToken cancellationToken)
    {
        var categories = await _unitOfWork.Categories.GetAllAsync();
        var totalItems = categories.Count;
        var pagedCategories = categories
            .Skip((request.Page - 1) * request.Size)
            .Take(request.Size)
            .Select(c => new GetAllCategoryQueryResponse
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            })
            .ToList();
        var response = new Pagination<GetAllCategoryQueryResponse>(pagedCategories, totalItems, request.Page, request.Size);
        return response;
    }
}
