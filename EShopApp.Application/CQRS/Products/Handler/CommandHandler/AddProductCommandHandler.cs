using EShopApp.Application.CQRS.Products.Command.Request;
using EShopApp.Application.CQRS.Products.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Products.Handler.CommandHandler;

public class AddProductCommandHandler : IRequestHandler<AddProductCommandRequest, ResponseModel<AddProductCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<AddProductCommandResponse>> Handle(AddProductCommandRequest request, CancellationToken cancellationToken)
    {
        var product = new Product()
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId
        };
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangeAsync();
        var response = new AddProductCommandResponse()
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId
        };
        return new ResponseModel<AddProductCommandResponse>(response);
    }
}
