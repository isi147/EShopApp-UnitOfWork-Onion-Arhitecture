namespace EShopApp.Application.CQRS.Products.Command.Response;

public class AddProductCommandResponse
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
}
