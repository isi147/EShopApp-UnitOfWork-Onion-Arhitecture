using EShopApp.DAL.SqlServer.DbContexts;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EShopApp.DAL.SqlServer.Repositories;

public class SqlProductRepository : SqlBaseRepository, IProductRepository
{
    public SqlProductRepository(string connectionString, EShopDbContext context) : base(connectionString, context)
    {
    }
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Delete(int id)
    {
        var product = _context.Products.FirstOrDefault(c => c.Id == id && !c.IsDeleted) ?? throw new Exception();
        product.IsDeleted = true;
        product.DeletedDate = DateTime.Now;
    }

    public Task<List<Product>> GetAllAsync()
    {
        return _context.Products.Where(c => !c.IsDeleted).ToListAsync();
    }

    public Task<Product> GetByIdAsync(int id)
    {
        var product = _context.Products.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        return product ?? throw new Exception();
    }

    public void Update(Product product)
    {
        var currentProduct = _context.Products.FirstOrDefault(c => c.Id == product.Id && !c.IsDeleted) ?? throw new Exception();
        _context.Products.Update(currentProduct);
    }
}
