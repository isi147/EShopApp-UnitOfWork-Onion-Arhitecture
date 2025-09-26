using EShopApp.Repository.Repositories;

namespace EShopApp.Repository.Common;

public interface IUnitOfWork
{
    public IProductRepository Products { get; }
    public ICategoryRepository Categories { get; }
    Task SaveChangeAsync();
}
