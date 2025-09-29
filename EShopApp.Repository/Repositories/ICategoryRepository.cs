using EShopApp.Domain.Entities.Concretes;

namespace EShopApp.Repository.Repositories;

public interface ICategoryRepository
{
    Task AddAsync(Category category);
    void Update(Category category);
    void Delete(int id);
    Task<Category> GetByIdAsync(int id);
    Task<List<Category>> GetAllAsync();
    Task<Category> GetCategoryWithProductById(int id);

}
