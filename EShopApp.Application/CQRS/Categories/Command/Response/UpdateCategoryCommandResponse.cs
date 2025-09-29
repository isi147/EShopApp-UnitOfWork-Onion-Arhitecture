namespace EShopApp.Application.CQRS.Categories.Command.Response;

public class UpdateCategoryCommandResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}
