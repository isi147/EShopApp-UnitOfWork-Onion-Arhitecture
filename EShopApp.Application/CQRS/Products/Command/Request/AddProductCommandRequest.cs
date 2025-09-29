using EShopApp.Application.CQRS.Products.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Products.Command.Request;

public class AddProductCommandRequest:IRequest<ResponseModel<AddProductCommandResponse>>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
}
