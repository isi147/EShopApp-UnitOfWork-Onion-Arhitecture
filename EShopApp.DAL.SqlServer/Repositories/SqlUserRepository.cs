using EShopApp.DAL.SqlServer.DbContexts;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EShopApp.DAL.SqlServer.Repositories;

public class SqlUserRepository : SqlBaseRepository, IUserRepository
{
    public SqlUserRepository(string connectionString, EShopDbContext context) : base(connectionString, context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsDeleted == false);
        return user;
    }

    public async Task RegiserAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }
}
