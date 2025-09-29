using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Command.Request;

public class UpdateCategoryCommandRequest:IRequest<ResponseModel<UpdateCategoryCommandResponse>>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

}
