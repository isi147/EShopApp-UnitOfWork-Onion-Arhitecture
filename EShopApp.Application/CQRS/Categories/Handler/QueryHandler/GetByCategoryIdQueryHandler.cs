using EShopApp.Application.CQRS.Categories.Query.Request;
using EShopApp.Application.CQRS.Categories.Query.Response;
using EShopApp.Common.Exceptions;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Handler.QueryHandler;

public class GetByCategoryIdQueryHandler : IRequestHandler<GetByCategoryIdQueryRequest, ResponseModel<GetByCategoryIdQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetByCategoryIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<GetByCategoryIdQueryResponse>> Handle(GetByCategoryIdQueryRequest request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }
        var response = new GetByCategoryIdQueryResponse()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
        return new ResponseModel<GetByCategoryIdQueryResponse>(response);


    }
}
