using EShopApp.Domain.Entities.Concretes;

namespace EShopApp.Repository.Repositories;

public interface IProductRepository
{
    Task AddAsync(Product category);
    void Update(Product category);
    void Delete(int id);
    Task<Product> GetByIdAsync(int id);
    Task<List<Product>> GetAllAsync();
}
