using EShopApp.Common.Exceptions;
using EShopApp.Common.GlobalResponse.Errors;
using System.Net;
using System.Text.Json;

namespace EShopAppWebApi.Middlewares;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    public ExceptionHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BadRequestException error)
        {
            var message = new ErrorResponse(error.Message, ErrorResponse.ErrorTypes.BAD_REQUEST);
            await WriteError(context, HttpStatusCode.BadRequest, message);
        }
        catch(NotFoundException error)
        {
            var message = new ErrorResponse(error.Message, ErrorResponse.ErrorTypes.NOT_FOUND);
            await WriteError(context, HttpStatusCode.NotFound, message);
        }
        //catch (Exception error)
        //{
        //    var message = new ErrorResponse(error.Message, ErrorResponse.ErrorTypes.NOT_FOUND);
        //    await WriteError(context, HttpStatusCode.InternalServerError, message);
        //}
        //catch (Exception error)
        //{
        //    var message = new ErrorResponse(error.Message, ErrorResponse.ErrorTypes.NOT_FOUND);
        //    await WriteError(context, HttpStatusCode.InternalServerError, message);
        //}
    }

    private async Task WriteError(HttpContext context, HttpStatusCode statusCode, ErrorResponse message)
    {
        context.Response.Clear();
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsJsonAsync(message);
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = JsonSerializer.Serialize(message, options);
        await context.Response.WriteAsync(json);
    }

}
