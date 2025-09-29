namespace EShopApp.Application.CQRS.Categories.Query.Response;

public class GetByCategoryIdQueryResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}
