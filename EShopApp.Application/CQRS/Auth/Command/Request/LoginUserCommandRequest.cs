using EShopApp.Application.CQRS.Auth.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Auth.Command.Request;

public class LoginUserCommandRequest : IRequest<ResponseModel<LoginUserCommandResponse>>
{
    public string Email { get; set; }
    public string Password { get; set; }
}
