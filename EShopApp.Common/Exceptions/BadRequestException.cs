namespace EShopApp.Common.Exceptions;

public class BadRequestException:Exception
{
    public BadRequestException(string message) : base(message)
    {
    }
}
