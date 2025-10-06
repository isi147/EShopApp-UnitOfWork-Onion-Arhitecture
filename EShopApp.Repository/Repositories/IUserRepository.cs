using EShopApp.Domain.Entities.Concretes;

namespace EShopApp.Repository.Repositories;

public interface IUserRepository
{
    Task RegiserAsync(User user);
    Task<User?> GetByEmailAsync(string email);
}
