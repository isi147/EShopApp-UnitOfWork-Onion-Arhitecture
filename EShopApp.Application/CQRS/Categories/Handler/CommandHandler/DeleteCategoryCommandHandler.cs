using EShopApp.Application.CQRS.Categories.Command.Request;
using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Categories.Handler.CommandHandler;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommandRequest, ResponseModel<DeleteCategoryCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<DeleteCategoryCommandResponse>> Handle(DeleteCategoryCommandRequest request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
        _unitOfWork.Categories.Delete(request.Id);
        await _unitOfWork.SaveChangeAsync();
        var response = new DeleteCategoryCommandResponse()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
        return new ResponseModel<DeleteCategoryCommandResponse>(response);
    }
}
