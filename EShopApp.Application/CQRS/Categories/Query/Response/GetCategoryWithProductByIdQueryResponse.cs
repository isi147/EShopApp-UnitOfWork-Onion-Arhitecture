using EShopApp.Domain.Entities.Concretes;

namespace EShopApp.Application.CQRS.Categories.Query.Response;

public class GetCategoryWithProductByIdQueryResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Product> Products { get; set; }
}
