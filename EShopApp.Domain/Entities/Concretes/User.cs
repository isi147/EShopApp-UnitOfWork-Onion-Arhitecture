using EShopApp.Domain.Entities.BaseEntities;

namespace EShopApp.Domain.Entities.Concretes;

public class User : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public UserType UserType { get; set; }
}
