using EShopApp.Domain.Entities.Concretes;

namespace EShopApp.Repository.Repositories;

public interface IOrderRepository
{
    Task AddOrderAsync(Order order);
    void DeleteOrder(int id);
    //Task<Order> GetOrderAsync(int id);
    Task<List<Order>> GetAllOrders();

}
