using EShopApp.Common.Exceptions;
using EShopApp.DAL.SqlServer.DbContexts;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EShopApp.DAL.SqlServer.Repositories;

public class SqlOrderRepository : SqlBaseRepository, IOrderRepository
{
    public SqlOrderRepository(string connectionString, EShopDbContext context) : base(connectionString, context)
    {
    }

    public async Task AddOrderAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
    }

    public async void DeleteOrder(int id)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id) ?? throw new NotFoundException("Order not found");
        order.IsDeleted = true;
        order.DeletedDate = DateTime.Now;
    }

    public async Task<List<Order>> GetAllOrders()
    {
        var orders = await _context.Orders.Include(p => p.Products).Where(o => o.IsDeleted == true).ToListAsync();
        return orders;
    }

    //public Task<Order> GetOrderAsync(int id)
    //{
    //    var order
    //}


}
