using EShopApp.Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;

namespace EShopApp.DAL.SqlServer.DbContexts;

public class EShopDbContext : DbContext
{
    public EShopDbContext(DbContextOptions<EShopDbContext> options) : base(options)
    {

    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<User> Users { get; set; }
}
