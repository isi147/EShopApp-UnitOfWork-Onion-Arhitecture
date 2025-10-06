namespace EShopApp.Domain.Entities.Concretes;

public class UserToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Token { get; set; }
    public DateTime ExpiredDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public User User { get; set; }
}
