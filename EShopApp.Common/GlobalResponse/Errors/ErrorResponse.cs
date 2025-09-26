namespace EShopApp.Common.GlobalResponse.Errors;

public class ErrorResponse
{

    public int Code { get; set; }
    public string Message { get; set; }
    public string ErrorType { get; set; }

    public ErrorResponse(string message, ErrorTypes errorType)
    {
        Code = (int)errorType;
        Message = message;
        ErrorType = errorType.ToString();
    }

    public enum ErrorTypes
    {
        BAD_REQUEST = 1,
        NOT_FOUND = 2,
        VALIDATION_ERROR = 3,
    }


}
