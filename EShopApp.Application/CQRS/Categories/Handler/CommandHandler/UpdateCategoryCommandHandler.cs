using EShopApp.Application.CQRS.Categories.Command.Request;
using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Common.Exceptions;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Handler.CommandHandler;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommandRequest, ResponseModel<UpdateCategoryCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<UpdateCategoryCommandResponse>> Handle(UpdateCategoryCommandRequest request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }
        category.Name = request.Name;
        category.Description = request.Description;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangeAsync();
        var response = new UpdateCategoryCommandResponse()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
        return new ResponseModel<UpdateCategoryCommandResponse>(response);

    }
}
