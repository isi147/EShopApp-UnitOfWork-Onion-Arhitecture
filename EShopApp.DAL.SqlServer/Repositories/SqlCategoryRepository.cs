using EShopApp.Common.Exceptions;
using EShopApp.DAL.SqlServer.DbContexts;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EShopApp.DAL.SqlServer.Repositories;

public class SqlCategoryRepository : SqlBaseRepository, ICategoryRepository
{
    public SqlCategoryRepository(string connectionString, EShopDbContext context) : base(connectionString, context)
    {
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public void Delete(int id)
    {
        var category = _context.Categories.FirstOrDefault(c => c.Id == id && !c.IsDeleted) ?? throw new NotFoundException("Category not found");
        category.IsDeleted = true;
        category.DeletedDate = DateTime.Now;
    }

    public Task<List<Category>> GetAllAsync()
    {
        return _context.Categories.Where(c => !c.IsDeleted).ToListAsync();
    }

    public Task<Category> GetByIdAsync(int id)
    {
        var category = _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        return category ?? throw new Exception();
    }

    public async Task<Category> GetCategoryWithProductById(int id)
    {
        var category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id && c.IsDeleted == false) ?? throw new NotFoundException("Product not found");
        return category ?? throw new Exception();
    }

    public void Update(Category category)
    {
        var existingCategory = _context.Categories.FirstOrDefault(c => c.Id == category.Id && !c.IsDeleted) ?? throw new Exception();
        _context.Categories.Update(existingCategory);
    }
}
