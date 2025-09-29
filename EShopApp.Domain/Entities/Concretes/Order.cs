using EShopApp.Domain.Entities.BaseEntities;

namespace EShopApp.Domain.Entities.Concretes;

public class Order:BaseEntity
{
    public int Id { get; set; }
    public string  OrderNumber { get; set; }
    public List<Product> Products { get; set; }     
}
