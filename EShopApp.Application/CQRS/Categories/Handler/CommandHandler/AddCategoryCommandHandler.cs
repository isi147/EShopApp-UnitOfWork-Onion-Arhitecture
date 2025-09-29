using EShopApp.Application.CQRS.Categories.Command.Request;
using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Handler.CommandHandler;

public class AddCategoryCommandHandler : IRequestHandler<AddCategoryCommandRequest, ResponseModel<AddCategoryCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<AddCategoryCommandResponse>> Handle(AddCategoryCommandRequest request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description
        };
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangeAsync();
        var response = new AddCategoryCommandResponse
        {
            Name = category.Name,
            Description = category.Description
        };
        return new ResponseModel<AddCategoryCommandResponse>(response);
    }
}
