namespace EShopApp.Application.CQRS.Auth.Command.Response;

public class RegistrationUserCommandResponse
{
    public int Id { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string Token { get; set; }
}
