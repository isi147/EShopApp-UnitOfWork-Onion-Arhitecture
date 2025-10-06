using EShopApp.DAL.SqlServer.DbContexts;
using EShopApp.DAL.SqlServer.Repositories;
using EShopApp.Repository.Common;
using EShopApp.Repository.Repositories;
using Microsoft.Extensions.Configuration;

namespace EShopApp.DAL.SqlServer.UnitOfWork;

public class SqlUnitOfWork : IUnitOfWork
{

    private readonly string _connectionString;
    private readonly EShopDbContext _context;

    public SqlUnitOfWork(IConfiguration configuratin, EShopDbContext context)
    {
        _connectionString = configuratin.GetConnectionString("DefaultConnection");
        _context = context;
    }

    public SqlCategoryRepository _categoryRepository;
    public SqlProductRepository _productRepository;
    public SqlOrderRepository _orderRepository;
    public SqlUserRepository _userRepository;


    public IProductRepository Products => _productRepository ??= new SqlProductRepository(_connectionString, _context);

    public ICategoryRepository Categories => _categoryRepository ??= new SqlCategoryRepository(_connectionString, _context);

    public IOrderRepository Orders => _orderRepository ??= new SqlOrderRepository(_connectionString, _context);

    public IUserRepository Users => _userRepository ??= new SqlUserRepository(_connectionString, _context);

    public async Task SaveChangeAsync()
    {
        await _context.SaveChangesAsync();
    }
}
