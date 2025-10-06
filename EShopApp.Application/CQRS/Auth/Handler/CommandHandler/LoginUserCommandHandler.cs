using EShopApp.Application.CQRS.Auth.Command.Request;
using EShopApp.Application.CQRS.Auth.Command.Response;
using EShopApp.Common.Extensions;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Helpers;
using EShopApp.Repository.Common;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EShopApp.Application.CQRS.Auth.Handler.CommandHandler;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommandRequest, ResponseModel<LoginUserCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration configuration;

    public LoginUserCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        this.configuration = configuration;
    }

    public async Task<ResponseModel<LoginUserCommandResponse>> Handle(LoginUserCommandRequest request, CancellationToken cancellationToken)
    {
        var loginProvider = Guid.NewGuid().ToString();  //muxtelif brauzerlerde login olma
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
        var hashedPassword = PasswordHasher.ComputeStringToSha256Hash(request.Password);
        if (user == null || user.PasswordHash != hashedPassword)
            throw new Exception("Email or Password is incorrect");
        var authClaims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FirstName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("LoginProvider", loginProvider),
            new Claim(ClaimTypes.Role, user.UserType.ToString()),
        };
        var token = TokenService.CreateToken(authClaims, configuration);
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        var response = new LoginUserCommandResponse
        {
            Token = tokenString,
            ExpiredDate = token.ValidTo,
        };
        return new ResponseModel<LoginUserCommandResponse>(response);
    }
}
