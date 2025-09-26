using EShopApp.DAL.SqlServer.DbContexts;

namespace EShopApp.DAL.SqlServer.Repositories;

public class SqlBaseRepository
{
    protected readonly string _connectionString;
    protected readonly EShopDbContext _context;

    public SqlBaseRepository(string connectionString, EShopDbContext context)
    {
        _connectionString = connectionString;
        _context = context;
    }
}
