using EShopApp.Application.CQRS.Auth.Command.Request;
using EShopApp.Application.CQRS.Auth.Command.Response;
using EShopApp.Common.Extensions;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Auth.Handler.CommandHandler;

public class RegistrationUserCommandHandler : IRequestHandler<RegistrationUserCommandRequest, ResponseModel<RegistrationUserCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public RegistrationUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<RegistrationUserCommandResponse>> Handle(RegistrationUserCommandRequest request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
        if (user != null)
            throw new Exception("This email is already registered");
        var hashedPassword = PasswordHasher.ComputeStringToSha256Hash(request.Password);
        var newUser = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = hashedPassword,
            UserType = request.UserType
        };
        await _unitOfWork.Users.RegiserAsync(newUser);
        await _unitOfWork.SaveChangeAsync();
        var response = new RegistrationUserCommandResponse
        {
            Id = newUser.Id,
            Firstname = newUser.FirstName,
            Lastname = newUser.LastName,
            Email = newUser.Email,
        };
        return new ResponseModel<RegistrationUserCommandResponse>(response);

    }
}
