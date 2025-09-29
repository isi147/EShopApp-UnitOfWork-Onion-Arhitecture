using EShopApp.Application.CQRS.Categories.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Query.Request;

public class GetAllCategoryQueryRequest:IRequest<Pagination<GetAllCategoryQueryResponse>>
{
    public int Page { get; set; }
    public int Size { get; set; }
}
