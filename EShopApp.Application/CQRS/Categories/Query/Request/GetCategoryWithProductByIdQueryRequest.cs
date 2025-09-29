using EShopApp.Application.CQRS.Categories.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Query.Request;

public class GetCategoryWithProductByIdQueryRequest : IRequest<ResponseModel<GetCategoryWithProductByIdQueryResponse>>
{
    public int Id { get; set; }
}
