using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Command.Request;

public class DeleteCategoryCommandRequest:IRequest<ResponseModel<DeleteCategoryCommandResponse>>
{
    public int Id { get; set; }
}
