using EShopApp.Application.CQRS.Auth.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain;
using MediatR;

namespace EShopApp.Application.CQRS.Auth.Command.Request;

public class RegistrationUserCommandRequest : IRequest<ResponseModel<RegistrationUserCommandResponse>>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public UserType UserType { get; set; }

}
