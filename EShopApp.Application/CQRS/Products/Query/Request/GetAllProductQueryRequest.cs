using EShopApp.Application.CQRS.Products.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Products.Query.Request;

public class GetAllProductQueryRequest:IRequest<Pagination<GetAllProductQueryResponse>>
{
    public int Page { get; set; }
    public int Size { get; set; }
}
